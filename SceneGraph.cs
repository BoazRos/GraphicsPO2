using System;
using OpenTK.Mathematics;
using Template;
using Assimp;
using System.Collections;
public class SceneGraph {

    public Node world = new();
    public List<Template.Mesh> meshes = new List<Template.Mesh>();
    public Dictionary<string, Texture> textures = new();
    public Dictionary<string, Shader> shaders = new();
    public Dictionary<Node, string> nodeToTexture = new Dictionary<Node, string>();

    public Matrix4 worldToCamera;
    public Matrix4 cameraToScreen;

    public SceneGraph(Matrix4 cameraToScreen) {

        Matrix4 a = Matrix4.CreateTranslation(1, 2, 3);
        Matrix4 b = Matrix4.CreateScale(2, 2, 2);
        Matrix4 c = negateTranslationScaling(a, b);


        this.cameraToScreen = cameraToScreen;
        world.Name = "world";

        //filePaths
        List<string> filePathsOfMeshes = new List<string>() {
            "../../../assets/floor.obj",
            "../../../assets/sphere.obj"
        };

        //local transfroms of mashes
        List<Matrix4> matrices = new List<Matrix4>() {
            Matrix4.CreateScale(20, 1, 20),
            Matrix4.CreateScale(20, 20, 20)
        };

        //Create Meshes
        for(int i = 0; i < filePathsOfMeshes.Count; i++) {
            Template.Mesh m = new(filePathsOfMeshes[i]);
            m.localTransform *= matrices[i];
            meshes.Add(m);
        }

        Node floor = createNode(0, "floor");
        nodeToTexture[floor] = "willempie"; 
    
        Node sphereGroup = new();
        sphereGroup.Name = "sphereGroup";
        sphereGroup.Transform = OpenToAss(Matrix4.CreateScale(2, 2, 2) * Matrix4.CreateTranslation(new Vector3(0, 0.5f, 2)));

        Node sphere0 = createNode(1, "sphere0");
        sphere0.Transform = OpenToAss(Matrix4.CreateScale(20, 20, 20));
        
        Node sphere1 = createNode(1, "sphere1");
        sphere1.Transform = OpenToAss(Matrix4.Identity);

        Node tijdelijk = new Node();
        Node father = new Node();
        //Add sphere line
        for(int i = 1; i < 10; i++) {
            Node nextSphere = createNode(1, "nextSphere" + i);
            Matrix4 localTransform = negateTranslationScaling(Matrix4.CreateScale(2), Matrix4.CreateTranslation(new Vector3(1, 1, 1)));
            nextSphere.Transform = OpenToAss(localTransform);
            tijdelijk.Children.Add(nextSphere);
            tijdelijk = nextSphere;
            
            if(i == 1) {
                father = nextSphere;
            }
        }

        //Add all nodes
        sphereGroup.Children.Add(sphere0);
        sphereGroup.Children.Add(sphere1);

        world.Children.Add(father);
        world.Children.Add(floor);
        //world.Children.Add(sphereGroup);

        //Texures
        textures.Add("wood", new Texture("../../../assets/wood.jpg"));
        textures.Add("basic", new Texture("../../../assets/whiteTexture.png"));
        textures.Add("willempie", new Texture("../../../assets/willempie.jpg"));

        //Shaders
        shaders.Add("phong", new Shader("../../../shaders/vs.glsl", "../../../shaders/fs.glsl"));
    }

    public void Render(Node node, Matrix4 parentToWorld) {
        
        foreach(Node child in node.Children) {
            Render(child, negateTranslationScaling(parentToWorld, AssToOpen(node.Transform)));
        }

        Shader shader = shaders["phong"];

        if(node.MeshIndices.Count > 0 ) {
            Matrix4 objectToParent = negateTranslationScaling(AssToOpen(node.Transform), meshes[node.MeshIndices[0]].localTransform);
            Matrix4 objectToWorld = negateTranslationScaling(objectToParent, parentToWorld);
            Matrix4 objectToCamera = objectToWorld * Camera.GetWorldToCamera();
            Matrix4 objectToScreen = objectToCamera * cameraToScreen;
            
            foreach (int meshIndex in node.MeshIndices) {
                string texture = nodeToTexture.ContainsKey(node) ? nodeToTexture[node] : "basic";
                meshes[meshIndex].Render(shader, objectToScreen, objectToWorld, textures[texture]);
            }
        }

    }

    public static Matrix4 AssToOpen(Matrix4x4 m) {
        return new Matrix4(
            m.A1, m.A2, m.A3, m.A4,
            m.B1, m.B2, m.B3, m.B4,
            m.C1, m.C2, m.C3, m.C4,
            m.D1, m.D2, m.D3, m.D4
        );
    }

    public static Matrix4x4 OpenToAss(Matrix4 m) {
        return new Matrix4x4(
            m.Column0.X, m.Column1.X, m.Column2.X, m.Column3.X,
            m.Column0.Y, m.Column1.Y, m.Column2.Y, m.Column3.Y,
            m.Column0.Z, m.Column1.Z, m.Column2.Z, m.Column3.Z,
            m.Column0.W, m.Column1.W, m.Column2.W, m.Column3.W
        );
    }

    public Node createNode(int mesh, string name) {
        Node node = new Node();
        node.MeshIndices.Add(mesh);
        node.Name = name;
        return node;
    }

    public Matrix4 negateTranslationScaling(Matrix4 a, Matrix4 b) {
        Vector3 tA = a.ExtractTranslation();
        Vector3 tB = b.ExtractTranslation();

        Matrix4 result = a * b;
        result.Column0 = new Vector4(result.Column0.X, result.Column0.Y, result.Column0.Z, tA.X + tB.X);
        result.Column1 = new Vector4(result.Column1.X, result.Column1.Y, result.Column1.Z, tA.Y + tB.Y);
        result.Column2 = new Vector4(result.Column2.X, result.Column2.Y, result.Column2.Z, tA.Z + tB.Z);
            
        return result;
    }
}
