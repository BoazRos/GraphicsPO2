using System;
using OpenTK.Mathematics;
using Template;
using Assimp;
using System.Collections;
public class SceneGraph {

    public Node world = new Node();
    public List<Template.Mesh> meshes = new List<Template.Mesh>();
    public Dictionary<string, Texture> textures = new();
    public Dictionary<string, Shader> shaders = new();

    public Matrix4 worldToCamera;
    public Matrix4 cameraToScreen;
    
    public SceneGraph(Matrix4 cameraToScreen) {
        this.cameraToScreen = cameraToScreen;
        
        Template.Mesh cMesh = new Template.Mesh("../../../assets/cubes.obj");
        meshes.Add(cMesh);    
        Node cube = new Node(); 
        cube.MeshIndices.Add(0);
        cube.Name = "c1";

        Node cube2 = new Node();
        cube2.MeshIndices.Add(0);
        cube2.Name = "c2";

        cube.Children.Add(cube2);

        world.Name = "world";
        world.Children.Add(cube);

        textures.Add("wood", new Texture("../../../assets/wood.jpg"));
        shaders.Add("basic", new Shader("../../../shaders/vs.glsl", "../../../shaders/fs.glsl"));
        shaders.Add("red", new Shader("../../../shaders/vs.glsl", "../../../shaders/testfs.glsl"));
    }

    public void Render(Node node, Matrix4 parentToWorld) {
        
        foreach(Node child in node.Children) {
            Render(child, parentToWorld * AssToOpen(node.Transform));
        }

        float scale = 2f;
        Shader shader = shaders["basic"];
        Matrix4 up = Matrix4.Identity;

        if (!node.HasChildren) {
            scale = 1f;
            shader = shaders["red"];
            up = Matrix4.CreateTranslation(0f, 5f, 0f);
        }

        int rotation = 0;
        Matrix4 objectToParent = Matrix4.CreateScale(scale) * Matrix4.CreateFromAxisAngle(new Vector3(0, 1, 0), rotation) * up;
        Matrix4 objectToWorld = objectToParent * parentToWorld;
        Matrix4 objectToCamera = objectToWorld * Camera.GetWorldToCamera();
        Matrix4 objectToScreen = objectToCamera * cameraToScreen;

        foreach (int meshIndex in node.MeshIndices) {
            meshes[meshIndex].Render(shader, objectToScreen, objectToWorld,textures["wood"]);
        }
    }

    public static Matrix4 AssToOpen(Matrix4x4 m) {
        return new Matrix4(
            m.A1, m.B1, m.C1, m.D1,
            m.A2, m.B2, m.C2, m.D2,
            m.A3, m.B3, m.C3, m.D3,
            m.A4, m.B4, m.C4, m.D4
        );
    }
}