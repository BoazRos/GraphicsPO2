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

        float horizontalAngleRad = MathHelper.DegreesToRadians(horizontalAngle);
        Matrix4 R1 = Matrix4.CreateFromAxisAngle(lookAtDirection, horizontalAngleRad);

        float verticalAngleRad = MathHelper.DegreesToRadians(verticalAngle);
        Matrix4 R2 = Matrix4.CreateFromAxisAngle(rightDirection, verticalAngleRad);

        Matrix4 T = Matrix4.CreateTranslation(-position);

        Matrix4 M = T * (R1 * R2);
        return M;
    }
}
