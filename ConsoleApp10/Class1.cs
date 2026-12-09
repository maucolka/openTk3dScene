
using OpenTK;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Input;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Meowukula
{
    internal class Class1 : GameWindow
    {

        
        
        float sensivity = 0.002f;

        float speed = 1.5f;

        Camera camera;

        private Vector2 lastPos;

        double time;

        Dictionary<string, RenderObject> renderObjects = new Dictionary<string, RenderObject>()
        {
            {"cube",new RenderObject(new Vector3(0f,-0.5f,1f),new float[]
{
    -0.5f, -0.5f, -0.5f,
     0.5f, -0.5f, -0.5f,
     0.5f,  0.5f, -0.5f,
    -0.5f,  0.5f, -0.5f,
    -0.5f, -0.5f,  0.5f,
     0.5f, -0.5f,  0.5f,
     0.5f,  0.5f,  0.5f,
    -0.5f,  0.5f,  0.5f,
}, new uint[]
{
    0, 3, 2,
    0, 2, 1,
    0, 4, 7,
    7, 3, 0,
    4, 5, 6,
    6, 7, 4,
    7, 3, 2,
    7, 6, 2,
    6, 2, 1,
    1, 5, 6,
    4, 1, 0,
    1, 4, 5
})
},
{
    "plane2", new RenderObject(new Vector3(-0.5f, 2f, 0.5f), new Vector3(45f, 90f, 0f), new float[]
    {
         0.5f,  0.5f, 0.0f,
         0.5f, -0.5f, 0.0f,
        -0.5f, -0.5f, 0.0f,
        -0.5f,  0.5f, 0.0f,
    }, new uint[]
    {
        0, 1, 2,
        0, 2, 3
    })
},
{
    "light_source", new RenderObject(position: new Vector3(1f, 1f, 1f), new Vector3(-45f), new Vector3(0.2f, 0.3f, 0.1f), new float[]
    {
        -0.5f, -0.5f, -0.5f,
         0.5f, -0.5f, -0.5f,
         0.5f,  0.5f, -0.5f,
        -0.5f,  0.5f, -0.5f,
        -0.5f, -0.5f,  0.5f,
         0.5f, -0.5f,  0.5f,
         0.5f,  0.5f,  0.5f,
        -0.5f,  0.5f,  0.5f,
    }, new uint[]
    {
        0, 3, 2,
        0, 2, 1,
        0, 4, 7,
        7, 3, 0,
        4, 5, 6,
        6, 7, 4,
        7, 3, 2,
        7, 6, 2,
        6, 2, 1,
        1, 5, 6,
        4, 1, 0,
        1, 4, 5
    })
}
        };

        Shader shader;

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            GL.Viewport(0, 0, Width, Height);
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        { 
            base.OnRenderFrame(e);
            
            GL.Clear(ClearBufferMask.ColorBufferBit);

            shader.Use();

            foreach (var obj in renderObjects.Values)
            {
                GL.BindVertexArray(obj.VertexArrayObject);

                shader.SetVec3("light", obj.Position - renderObjects["light_source"].Position);
                shader.SetMatrix4("model", Matrix4.CreateScale(obj.Scale) * Matrix4.CreateRotationX(MathHelper.DegreesToRadians(obj.Rotation.X)) * Matrix4.CreateRotationY(MathHelper.DegreesToRadians(obj.Rotation.Y)) * Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(obj.Rotation.Z)) * Matrix4.CreateTranslation(obj.Position));
                shader.SetMatrix4("view", camera.GetViewMatrix());
                shader.SetMatrix4("projection", camera.GetProjectionMatrix());

                GL.DrawElements(PrimitiveType.Triangles, obj.Indices.Length, DrawElementsType.UnsignedInt, 0);
            }


                SwapBuffers();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            
            CursorGrabbed = true;

            camera = new Camera(Vector3.UnitZ * 3, Width / (float)Height);

            GL.ClearColor(0.1f, 0.2f, 0.3f, 1.0f);

            shader = new Shader(Path.Combine(AppContext.BaseDirectory,"..\\..\\shaders\\shader.vert"),
               Path.Combine(AppContext.BaseDirectory ,"..\\..\\shaders\\shader.frag"));


            shader.Use();

            foreach (var renderObject in renderObjects.Values)
            {
                renderObject.VertexArrayObject = GL.GenVertexArray();
                renderObject.VertexBufferObject = GL.GenBuffer();
                renderObject.ElementBufferObject = GL.GenBuffer();
                renderObject.NormalBufferObject = GL.GenBuffer();

                GL.BindVertexArray(renderObject.VertexArrayObject);

                GL.BindBuffer(BufferTarget.ArrayBuffer, renderObject.VertexBufferObject);
                GL.BufferData(BufferTarget.ArrayBuffer, renderObject.Vertices.Length * sizeof(float), renderObject.Vertices, BufferUsageHint.StaticDraw);

                GL.BindBuffer(BufferTarget.ElementArrayBuffer, renderObject.ElementBufferObject);
                GL.BufferData(BufferTarget.ElementArrayBuffer, renderObject.Indices.Length * sizeof(uint), renderObject.Indices, BufferUsageHint.StaticDraw);

                GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
                GL.EnableVertexAttribArray(0);

                float[] normals = new float[renderObject.Indices.Length];
                normals = renderObject.GetNormals().SelectMany(n => new float[] { n.X, n.Y, n.Z }).ToArray();

                for (int i = 0; i < renderObject.Indices.Length / 3; i++)
                {
                    Console.WriteLine($"{normals[i * 3]}, {normals[i * 3 + 1]}, {normals[i * 3 + 2]} name: {renderObjects.First(n => n.Value == renderObject).Key}");
                  
                  
                }
                GL.BindBuffer(BufferTarget.ArrayBuffer, renderObject.NormalBufferObject);
                GL.BufferData(BufferTarget.ArrayBuffer, normals.Length * sizeof(float), normals, BufferUsageHint.StaticDraw);

                GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
                GL.EnableVertexAttribArray(1);

                //GL.VertexAttribDivisor(1, 1);
            }
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            if(!Focused)
            {
                return;
            }

            Vector2 mouse = new Vector2(Mouse.GetState().X, Mouse.GetState().Y);

            float deltaX = mouse.X - lastPos.X;
            float deltaY = mouse.Y - lastPos.Y;
            lastPos = new Vector2(mouse.X, mouse.Y);

            if(deltaX != 0)
            {
                camera.Yaw += deltaX * sensivity;
            }
            if (deltaY != 0)
            {
                camera.Pitch -= deltaY * sensivity;
            }

            if (Focused)
            {
                Mouse.SetPosition(x: Width / 2f, y: Height / 2f);
            }

            KeyboardState input = Keyboard.GetState();

            Vector3 moveDir = Vector3.Zero;

            if (input.IsKeyDown(Key.W))
            {
                moveDir += camera.Front;
            }
            if (input.IsKeyDown(Key.S))
            {
                moveDir -= camera.Front;
            }
            if(input.IsKeyDown(Key.A))
            {
                moveDir -= camera.Right;
            }
            if (input.IsKeyDown(Key.D))
            {
                moveDir += camera.Right;
            }
            if(input.IsKeyDown(Key.Space))
            {
                moveDir += Vector3.UnitY;
            }
            if (input.IsKeyDown(Key.ShiftLeft))
            {
                moveDir -= Vector3.UnitY;
            }

            if(moveDir != Vector3.Zero)
                camera.Position += Vector3.Normalize(moveDir) * speed * (float)e.Time;

            if (input.IsKeyDown(Key.Escape))
            {
                Exit();
            }

        }

        public Class1(int width, int height) : base(width, height)
        {
        }

        protected override void OnUnload(EventArgs e)
        {
            // Unbind all the resources by binding the targets to 0/null.
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.BindVertexArray(0);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
            GL.UseProgram(0);

            // Delete all the resources
            foreach (var obj in renderObjects.Values)
            {
                GL.DeleteBuffer(obj.VertexBufferObject);
                GL.DeleteBuffer(obj.NormalBufferObject);
                GL.DeleteBuffer(obj.ElementBufferObject);
                GL.DeleteVertexArray(obj.VertexArrayObject);
            }

            GL.DeleteProgram(shader.Handle);

            shader.Dispose();

            base.OnUnload(e);
        }
    }


    public class RenderObject
    {
        public int VertexArrayObject { get; set; }
        public int ElementBufferObject { get; set; }   

        public int NormalBufferObject { get; set; }

        public int VertexBufferObject { get; set; }

        public uint[] Indices { get; set; }

        public float[] Vertices { get; set; }

        public Vector3 Position { get; set; }

        public Vector3 Rotation { get; set; }

        public Vector3 Scale { get; set; }

        public Vector3[] GetNormals()
        {
           Vector3[] n = new Vector3[Indices.Length - 2];
            for(int i = 0; i < n.Length; i++)
            {
                Vector3 v1 = new Vector3(Vertices[Indices[i] * 3], Vertices[Indices[i] * 3 + 1], Vertices[Indices[i] * 3 + 2]);
                Vector3 v2 = new Vector3(Vertices[Indices[i + 1] * 3], Vertices[Indices[i + 1] * 3 + 1], Vertices[Indices[i + 1] * 3 + 2]);
                Vector3 v3 = new Vector3(Vertices[Indices[i + 2] * 3], Vertices[Indices[i + 2] * 3 + 1], Vertices[Indices[i  + 2] * 3 + 2]);
                n[i] = Vector3.Normalize(Vector3.Cross(v2 - v1, v3 - v1));
            }
            return n;
        }

        public RenderObject(Vector3 position, Vector3 rotation, Vector3 scale,float[] vertices, uint[] indices)
        {
            Position = position;
            Rotation = rotation;
            Scale = scale;
            Vertices = vertices;
            Indices = indices;
        }

        public RenderObject(Vector3 position, Vector3 rotation,float[] vertices, uint[] indices)
        {
            Position = position;
            Rotation = rotation;
            Scale = Vector3.One;
            Vertices = vertices;
            Indices = indices;
        }

        public RenderObject(Vector3 position,float[] vertices, uint[] indices)
        {
            Position = position;
            Rotation = Vector3.Zero;
            Scale = Vector3.One;
            Vertices = vertices;
            Indices = indices;
        }

        public RenderObject(float[] vertices, uint[] indices)
        {
            Position = Vector3.Zero;
            Rotation = Vector3.Zero;
            Scale = Vector3.One;
            Vertices = vertices;
            Indices = indices;
        }

        public RenderObject(float[] vertices)
        {
            Position = Vector3.Zero;
            Rotation = Vector3.Zero;
            Scale = Vector3.One;
            Vertices = vertices;
        }
    }
}

