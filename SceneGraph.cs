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
        
        Matrix4x4 a = OpenToAss(Matrix4.CreateTranslation(1, 2, 3));
        
        this.cameraToScreen = cameraToScreen;
        world.Name = "world";

        //filePaths
        List<string> filePathsOfMeshes = new List<string>() {
            "../../../assets/floor.obj",
            "../../../assets/sphere.obj"
        };

        //local transfroms of mashes
        List<Matrix4> matrices = new List<Matrix4>() {
            Matrix4.CreateTranslation(new Vector3(0, 0, 0)) * Matrix4.CreateScale(20, 1, 20),
            Matrix4.CreateTranslation(new Vector3(0, 0, 0)) * Matrix4.CreateScale(20, 20, 20)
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
        sphereGroup.Transform = OpenToAss(Matrix4.CreateTranslation(new Vector3(0, 0.5f, 2)) * Matrix4.CreateScale(2, 2, 2));

        Node sphere0 = createNode(1, "sphere0");
        sphereGroup.Children.Add(sphere0);
        sphere0.Transform = OpenToAss(Matrix4.CreateScale(20, 20, 20));
        

        Node sphere1 = createNode(1, "sphere1");
        sphereGroup.Children.Add(sphere1);
        sphere1.Transform = OpenToAss(Matrix4.CreateTranslation(new Vector3(0, 0, 0)));

        //Add all nodes
        world.Children.Add(floor);
        world.Children.Add(sphereGroup);

        //Texures
        textures.Add("wood", new Texture("../../../assets/wood.jpg"));
        textures.Add("basic", new Texture("../../../assets/whiteTexture.png"));
        textures.Add("willempie", new Texture("../../../assets/willempie.jpg"));

        //Shaders
        shaders.Add("phong", new Shader("../../../shaders/vs.glsl", "../../../shaders/fs.glsl"));
    }

    public void Render(Node node, Matrix4 parentToWorld) {
        
        foreach(Node child in node.Children) {
            Render(child, parentToWorld * AssToOpen(node.Transform));
        }

        Shader shader = shaders["phong"];

        if(node.MeshIndices.Count > 0 ) {
            Matrix4 objectToParent = AssToOpen(node.Transform) * meshes[node.MeshIndices[0]].localTransform;
            Matrix4 objectToWorld = objectToParent * parentToWorld;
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
            m.A1, m.B1, m.C1, m.D1,
            m.A2, m.B2, m.C2, m.D2,
            m.A3, m.B3, m.C3, m.D3,
            m.A4, m.B4, m.C4, m.D4
        );
    }

    public static Matrix4x4 OpenToAss(Matrix4 m) {
        return new Matrix4x4(
            m.Column0.X, m.Column0.Y, m.Column0.Z, m.Column0.W,
            m.Column1.X, m.Column1.Y, m.Column1.Z, m.Column1.W,
            m.Column2.X, m.Column2.Y, m.Column2.Z, m.Column2.W,
            m.Column3.X, m.Column3.Y, m.Column3.Z, m.Column3.W
        );
    }

    public Node createNode(int mesh, string name) {
        Node node = new Node();
        node.MeshIndices.Add(mesh);
        node.Name = name;
        return node;
    }
}
/*    public class BNode {
        public Node Node = new Node();
        public List<int> MeshIndices {
            get { return Node.MeshIndices; }
        }

        public string Name { 
            get { return Node.Name; } 
            set { Node.Name = value; }
        }

        public List<BNode> Ch
        public List<string> textures = new List<string>();
    }*/