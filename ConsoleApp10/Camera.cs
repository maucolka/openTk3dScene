using OpenTK;
using System;

namespace Meowukula
{
    internal class Camera
    {
        private Vector3 position;
        private float aspectRatio;

        public Vector3 Position
        {
            get { return position; }
            set { position = value; }
        }
        public Camera(Vector3 position, float aspectRatio) 
        { 
            this.position = position;
            this.aspectRatio = aspectRatio;
            UpdateVectors();
        }

        public Matrix4 GetViewMatrix()
        {
            return Matrix4.LookAt(position, position + front, up);
        }

        public Matrix4 GetProjectionMatrix()
        {
            return Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(45f), aspectRatio, 0.1f, 100f);
        }

        private float pitch = 0f;

        private float yaw = -90f;

        private Vector3 front = Vector3.UnitZ;
        private Vector3 up = Vector3.UnitY;
        private Vector3 right = Vector3.UnitX;

        public Vector3 Front{
            get => front;
        }

        public Vector3 Up
        {
            get => up;
        }

        public Vector3 Right
        {
            get => right;
        }

        public float Pitch
        {
            get => pitch;
            set
            {
                pitch = MathHelper.Clamp(value,MathHelper.DegreesToRadians(-89f), MathHelper.DegreesToRadians(89f));
                UpdateVectors();
            }
        }

        public float Yaw 
        {
            get => yaw;
            set
            {
                yaw = value;
                UpdateVectors();
            }
        }

        private void UpdateVectors()
        {
            // First, the front matrix is calculated using some basic trigonometry.
            front.X = (float)(Math.Cos(pitch) * Math.Cos(yaw));
            front.Y = (float)(Math.Sin(pitch));
            front.Z = (float)(Math.Cos(pitch) * Math.Sin(yaw));

            // We need to make sure the vectors are all normalized, as otherwise we would get some funky results.
            front = Vector3.Normalize(front);
            // Calculate both the right and the up vector using cross product.
            // Note that we are calculating the right from the global up; this behaviour might
            // not be what you need for all cameras so keep this in mind if you do not want a FPS camera.
            right = Vector3.Normalize(Vector3.Cross(front, Vector3.UnitY));
            up = Vector3.Normalize(Vector3.Cross(right, front));
        }
    }
}
