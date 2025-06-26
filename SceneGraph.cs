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
        Template.Mesh headMesh = new Template.Mesh("../../../assets/head.obj");
        headMesh.localTransform *= Matrix4.CreateTranslation(new Vector3(0, 5, 0)) * Matrix4.CreateScale(5, 5, 5);
        meshes.Add(cMesh); 
        meshes.Add(headMesh);

        Node cube = new Node(); 
        cube.MeshIndices.Add(0);
        cube.Name = "c1";
        
        Node cube2 = new Node();
        cube2.MeshIndices.Add(0);
        cube2.Name = "c2";

        Node head = new Node();
        head.MeshIndices.Add(1);
        head.Name = "head";

        cube.Children.Add(cube2);

        world.Name = "world";
        world.Children.Add(cube);
        world.Children.Add(head);

        textures.Add("wood", new Texture("../../../assets/wood.jpg"));
        shaders.Add("basic", new Shader("../../../shaders/vs.glsl", "../../../shaders/fs.glsl"));
        //shaders.Add("red", new Shader("../../../shaders/vs.glsl", "../../../shaders/testfs.glsl"));
    }

    public void Render(Node node, Matrix4 parentToWorld) {
        
        foreach(Node child in node.Children) {
            Render(child, parentToWorld * AssToOpen(node.Transform));
        }

        Shader shader = shaders["basic"];

        if(node.MeshIndices.Count > 0 ) {
            Matrix4 objectToParent = meshes[node.MeshIndices[0]].localTransform;
            Matrix4 objectToWorld = objectToParent * parentToWorld;
            Matrix4 objectToCamera = objectToWorld * Camera.GetWorldToCamera();
            Matrix4 objectToScreen = objectToCamera * cameraToScreen;
            
            foreach (int meshIndex in node.MeshIndices) {
                meshes[meshIndex].Render(shader, objectToScreen, objectToWorld, textures["wood"]);
            }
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