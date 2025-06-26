using System;
using OpenTK.Mathematics;

public static class Camera {

    public static Vector3 lookAtDirection = new Vector3(0, -1, 0);
    public static Vector3 upDirection = new Vector3(0, 0, 1);
    public static Vector3 rightDirection = new Vector3(1, 0, 0);
    public static Vector3 position = new Vector3(0, 0, 0);

    public static float horizontalAngle = 0;
    public static float verticalAngle = 0;

    public static Quaternion orientation = Quaternion.Identity;
    public static Vector3 w {
        get{
            return (-lookAtDirection / lookAtDirection.Length);
        }
    } 
    public static Vector3 u {
        get{
            return Vector3.Cross(upDirection, lookAtDirection) / Vector3.Cross(upDirection, lookAtDirection).Length;
        }
    } 
    public static Vector3 v {
        get{ 
            return Vector3.Cross(w, u);
        }
    }
    public static Matrix4 GetWorldToCamera() {
        return Matrix4.LookAt(position, position + lookAtDirection, upDirection);
    }
}
