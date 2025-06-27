using System;
using OpenTK.Mathematics;

public static class Camera {

    //public static Vector3 lookAtDirection = new Vector3(1, 0, 0);
    //public static Vector3 upDirection = new Vector3(0, 1, 0);
    //public static Vector3 rightDirection = new Vector3(0, 0, -1);
    //public static Vector3 position = new Vector3(0, 0, 0);

    public static Vector3 lookAtDirection = new Vector3(0, 0, 1);
    public static Vector3 upDirection = new Vector3(0, 1, 0);
    public static Vector3 rightDirection = new Vector3(1, 0, 0);
    public static Vector3 position = new Vector3(-20, 20, -50);
    public static Matrix4 GetWorldToCamera()
    {
        return Matrix4.LookAt(position, position + lookAtDirection, upDirection);
    }
}
