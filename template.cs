using System.Globalization;
using System.Runtime.InteropServices;
using Assimp;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

// The template provides you with a window which displays a 'linear frame buffer', i.e.
// a 1D array of pixels that represents the graphical contents of the window.

// Under the hood, this array is encapsulated in a 'Surface' object, and copied once per
// frame to an OpenGL texture, which is then used to texture 2 triangles that exactly
// cover the window. This is all handled automatically by the template code.

// Before drawing the two triangles, the template calls the Tick method in MyApplication,
// in which you are expected to modify the contents of the linear frame buffer.

// After (or instead of) rendering the triangles you can add your own OpenGL code.

// We will use both the pure pixel rendering as well as straight OpenGL code in the
// tutorial. After the tutorial you can throw away this template code, or modify it at
// will, or maybe it simply suits your needs.

namespace Template
{
    public class OpenTKApp : GameWindow
    {

        public const bool allowPrehistoricOpenGL = false; // not supported on MacOS
        public static readonly bool isMac = RuntimeInformation.IsOSPlatform(OSPlatform.OSX);

        static int screenID;            // unique integer identifier of the OpenGL texture
        static MyApplication? app;       // instance of the application
        static bool terminated = false; // application terminates gracefully when this is true

        ScreenQuad? quad;
        Shader? screenShader;

        public bool mouseDown = false;

        public OpenTKApp()
            : base(GameWindowSettings.Default, new NativeWindowSettings()
            {
                ClientSize = new Vector2i(640, 360),
                Profile = (allowPrehistoricOpenGL && !isMac) ? ContextProfile.Compatability : ContextProfile.Core,
                Flags = (isMac ? ContextFlags.Default : ContextFlags.Debug)
                    | ((allowPrehistoricOpenGL && !isMac) ? ContextFlags.Default : ContextFlags.ForwardCompatible),
            })
        {
        }

        // Debug output (not supported on MacOS)
        public void DebugCallback(DebugSource source, DebugType type, int id, DebugSeverity severity, int length, IntPtr message, IntPtr userParam)
        {
            Dictionary<DebugSource, string> sourceStrings = new Dictionary<DebugSource, string>
            {
                { DebugSource.DebugSourceApi, "API - A call to the OpenGL API" },
                { DebugSource.DebugSourceWindowSystem, "Window System - A call to a window system API" },
                { DebugSource.DebugSourceShaderCompiler, "Shader Compiler" },
                { DebugSource.DebugSourceThirdParty, "Third Party - A third party application associated with OpenGL" },
                { DebugSource.DebugSourceApplication, "Application - A call to GL.DebugMessageInsert() in this application" },
                { DebugSource.DebugSourceOther, "Other" },
                { DebugSource.DontCare, "Ignored" },
            };
            string? sourceString;
            if (!sourceStrings.TryGetValue(source, out sourceString)) sourceString = "Unknown";
            string? typeString = Enum.GetName(type);
            if (typeString != null) typeString = typeString.Substring(9);
            string? severityString = Enum.GetName(severity);
            if (severityString != null) severityString = severityString.Substring(13);
            Console.Error.WriteLine("OpenGL Error:\n  Source: " + sourceString + "\n  Type: " + typeString + "\n  Severity: " + severityString
                + "\n  Message ID: " + id + "\n  Message: " + Marshal.PtrToStringAnsi(message, length) + "\n");
        } // put a breakpoint here and inspect the stack to pinpoint where the error came from

        protected override void OnLoad()
        {
            base.OnLoad();
            // called during application initialization
            Console.WriteLine("OpenGL Version: " + GL.GetString(StringName.Version) + " (" + (Profile == ContextProfile.Compatability ? "Compatibility" : Profile) + " profile)");
            Console.WriteLine("OpenGL Renderer: " + GL.GetString(StringName.Renderer) + (GL.GetString(StringName.Vendor) == "Intel" ? " (read DiscreteGPU.txt if you have another GPU that you would like to use)" : ""));
            // configure debug output (not supported on MacOS)
            if (!isMac)
            {
                GL.Enable(EnableCap.DebugOutput);
                // disable all debug messages
                GL.DebugMessageControl(DebugSourceControl.DontCare, DebugTypeControl.DontCare, DebugSeverityControl.DontCare, 0, new int[0], false);
                // enable selected debug messages based on source, type, and severity
                foreach (DebugSourceControl source in new DebugSourceControl[] { DebugSourceControl.DebugSourceApi, DebugSourceControl.DebugSourceShaderCompiler })
                {
                    foreach (DebugTypeControl type in new DebugTypeControl[] { DebugTypeControl.DebugTypeError, DebugTypeControl.DebugTypeDeprecatedBehavior, DebugTypeControl.DebugTypeUndefinedBehavior, DebugTypeControl.DebugTypePortability })
                    {
                        foreach (DebugSeverityControl severity in new DebugSeverityControl[] { DebugSeverityControl.DebugSeverityHigh })
                        {
                            GL.DebugMessageControl(source, type, severity, 0, new int[0], true);
                        }
                    }
                }
                GL.DebugMessageCallback(DebugCallback, (IntPtr)0);
            }
            // prepare for rendering
            GL.ClearColor(0, 0, 0, 0);
            GL.Disable(EnableCap.DepthTest);
            Surface screen = new(ClientSize.X, ClientSize.Y);
            app = new MyApplication(screen);
            screenID = app.screen.GenTexture();
            if (allowPrehistoricOpenGL)
            {
                GL.Enable(EnableCap.Texture2D);
                GL.Hint(HintTarget.PerspectiveCorrectionHint, HintMode.Nicest);
            }
            else
            {
                quad = new ScreenQuad();
                screenShader = new Shader("../../../shaders/screen_vs.glsl", "../../../shaders/screen_fs.glsl");
            }
            app.Init();
        }
        protected override void OnUnload()
        {
            base.OnUnload();
            // called upon app close
            GL.DeleteTextures(1, ref screenID);
        }
        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);
            // called upon window resize. Note: does not change the size of the pixel buffer.
            int retinaScale = isMac ? 2 : 1; // this code assumes all Macs have retina displays
            GL.Viewport(0, 0, retinaScale * e.Width, retinaScale * e.Height);
            if (allowPrehistoricOpenGL)
            {
                GL.MatrixMode(MatrixMode.Projection);
                GL.LoadIdentity();
                GL.Ortho(-1.0, 1.0, -1.0, 1.0, 0.0, 4.0);
            }
        }
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);
            // called once per frame; app logic
            var keyboard = KeyboardState;
            if (keyboard[Keys.Escape]) terminated = true;
            CameraMovement(keyboard, (float) e.Time);
        }
        public void CameraMovement(KeyboardState keyboard, float deltaTime) {
            //Keyboard
            float movementSpeed = 20f;
            Vector3 movementVector = Vector3.Zero;

            //Handels camera movement
            if (keyboard[Keys.W]) movementVector  += Camera.lookAtDirection;
            if (keyboard[Keys.A]) movementVector += Camera.rightDirection;
            if (keyboard[Keys.S]) movementVector -= Camera.lookAtDirection;
            if (keyboard[Keys.D]) movementVector -= Camera.rightDirection;
            if (keyboard[Keys.Space]) movementVector += Camera.upDirection;
            if (keyboard[Keys.LeftShift]) movementVector -= Camera.upDirection;

            Camera.position += movementVector * deltaTime * movementSpeed;
        }

        public void CameraRotation(float deltaX, float deltaY) {

            float sensitivity = 0.5f;

            Camera.horizontalAngle += deltaX * sensitivity;
            Camera.verticalAngle -= deltaY * sensitivity;
            Camera.verticalAngle = Math.Clamp(Camera.verticalAngle, -89.9f, 89.9f);

            float horizontalRad = MathHelper.DegreesToRadians(Camera.horizontalAngle);
            float verticalRad = MathHelper.DegreesToRadians(Camera.verticalAngle);

            //Matrix4 horizontalRot = Matrix4.CreateFromAxisAngle(Camera.upDirection, horizontalRad);
            //Matrix4 verticalRot = Matrix4.CreateFromAxisAngle(Camera.rightDirection, verticalRad);

            Vector3 forward;
            forward.X = MathF.Cos(verticalRad) * MathF.Sin(horizontalRad);
            forward.Y = -MathF.Cos(verticalRad) * MathF.Cos(horizontalRad); 
            forward.Z = MathF.Sin(verticalRad);

            Camera.lookAtDirection = forward.Normalized();

            Vector3 worldUp = Vector3.UnitZ;

            //Matrix4 rotation = verticalRot * horizontalRot;
        
            //Camera.lookAtDirection = Vector3.TransformVector(new Vector3(0, -1, 0), rotation).Normalized();
            Camera.rightDirection = Vector3.Cross(worldUp, Camera.lookAtDirection).Normalized();
            Camera.upDirection = Vector3.Cross(Camera.lookAtDirection, Camera.rightDirection);
        }
         
        protected override void OnMouseMove(MouseMoveEventArgs e) {
            base.OnMouseMove(e);

            if (mouseDown) {
                CameraRotation(e.DeltaX, e.DeltaY);
            }
        }

        protected override void OnMouseDown(MouseButtonEventArgs e) {
            base.OnMouseDown(e);

            mouseDown = true;
        }
        protected override void OnMouseUp(MouseButtonEventArgs e) {
            base.OnMouseDown(e);

            mouseDown = false;
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            // called once per frame; render
            if (app != null) app.Tick();
            if (terminated)
            {
                Close();
                return;
            }
            // convert MyApplication.screen to OpenGL texture
            if (app != null)
            {
                GL.ClearColor(Color4.Black);
                GL.Disable(EnableCap.DepthTest);
                GL.BindTexture(TextureTarget.Texture2D, screenID);
                GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba,
                               app.screen.width, app.screen.height, 0,
                               PixelFormat.Bgra,
                               PixelType.UnsignedByte, app.screen.pixels
                             );
                if (allowPrehistoricOpenGL)
                {
                    GL.Enable(EnableCap.Texture2D);
                    GL.Color3(1.0f, 1.0f, 1.0f);
                    // draw screen filling quad
                    GL.MatrixMode(MatrixMode.Modelview);
                    GL.LoadIdentity();
                    GL.MatrixMode(MatrixMode.Projection);
                    GL.LoadIdentity();
                    GL.Begin(OpenTK.Graphics.OpenGL.PrimitiveType.Quads);
                    GL.TexCoord2(0.0f, 1.0f); GL.Vertex2(-1.0f, -1.0f);
                    GL.TexCoord2(1.0f, 1.0f); GL.Vertex2(1.0f, -1.0f);
                    GL.TexCoord2(1.0f, 0.0f); GL.Vertex2(1.0f, 1.0f);
                    GL.TexCoord2(0.0f, 0.0f); GL.Vertex2(-1.0f, 1.0f);
                    GL.End();
                    GL.Disable(EnableCap.Texture2D);
                }
                else
                {
                    if (quad != null && screenShader != null)
                        quad.Render(screenShader, screenID);
                }
                // prepare for generic OpenGL rendering
                GL.Enable(EnableCap.DepthTest);
                GL.Clear(ClearBufferMask.DepthBufferBit);
                // do OpenGL rendering
                app.RenderGL();
            }
            // tell OpenTK we're done rendering
            SwapBuffers();
        }
        public static void Main()
        {
            // entry point
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            using OpenTKApp app = new();
            app.UpdateFrequency = 30.0;
            app.Run();
        }
    }
}