using System;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

public static class Camera {

    public static Vector3 forwardDirection = new Vector3(0, 0, 1);
    public static Vector3 upDirection = new Vector3(0, 1, 0);
    public static Vector3 rightDirection = new Vector3(1, 0, 0);
    public static Vector3 position = new Vector3(0, 0, 0);
    public static Quaternion orientation = Quaternion.Identity;

    public static Matrix4 GetWorldToCamera() {
        Matrix4 positionMatrix = Matrix4.CreateTranslation(-position);
        
        Vector4 x = new Vector4(rightDirection, 0);
        Vector4 y = new Vector4(upDirection, 0);
        Vector4 z = new Vector4(forwardDirection, 0);
        Vector4 h = new Vector4(0, 0, 0, 1);
        Matrix4 rotationMatrix = new Matrix4(x, y, z, h);
        
        Matrix4 worldToCamera = positionMatrix * rotationMatrix;
        return worldToCamera;
    }
}
