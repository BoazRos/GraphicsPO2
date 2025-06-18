using OpenTK.Mathematics;

namespace INFOGR2025TemplateP2
{
    public class Light
    {
        public Vector3 location;
        public Vector3 lightColor;

        //light constructor

        public Light(Vector3 location, Vector3 lightColor)
        {
            this.location = location;
            this.lightColor = lightColor;
        }
        public Light(Vector3 location)
        {
            this.location = location;
            this.lightColor = new Vector3(1f, 1f, 1f);
        }
    }
}
