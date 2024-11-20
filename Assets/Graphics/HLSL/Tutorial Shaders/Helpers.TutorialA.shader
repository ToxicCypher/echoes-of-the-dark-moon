Shader "Custom/Helpers/TutorialA"
{
    //Place Properties that will show in the inspector here.
    Properties
    {
        //ref    name         type       value
        _Color("Base Color", color) = (1,1,1,1) //RGBA (Vector4)
    }

    // Majority of shader code goes in here.
    SubShader
    {
        // Tags tell the material how it should render.
        Tags { "RenderType"="Opaque" }

        // Level of detail.
        LOD 100

        // Can have multiple passes.
        Pass
        {
            CGPROGRAM // this is the beginning of the 'meat' of the shader.

            // This is declaring the vertex shader.
            #pragma vertex vert // Runs on every vertice.
            
            // This is declaring the fragment (or pixel) shader.
            #pragma fragment frag // Runs on every pixel.

            // This is importing the file specified - pretty much just importing a package that contains shader fucntionality.
            #include "UnityCG.cginc"

            // We can declare properties here.
            fixed4 _Color;

            // This is object/mesh data. This is the data coming from the mesh this shader is applied to.
            struct appdata 
            {
                //                 Type
                float4 vertex : POSITION; //The position of each vertex.
            };

            // This is a way for us to pass data from the vertex shader to the fragment shader.
            struct v2f // (Vert to fragment)
            {
                //                 Type
                float4 vertex : SV_POSITION;
            };



            //This is the vertex shader.
            v2f vert (appdata v) // <- takes in our mesh data which in this case only contains vertex.
            {
                v2f o; //initializing the output of the function.
                o.vertex = UnityObjectToClipPos(v.vertex); //This essentially takes the objects vertex data and puts it in the right position infront of the camera. //assigning the current vertex to the vertex shader output. Of course we arent doing anything to it here yet.
                return o;
            }

            fixed4 frag (v2f i) : SV_Target // Takes in the data that we made int he vertex shader. 'i' for input. SV_TARGET means it is opening a color/single target?
            {
                //fixed, half and float are all options, which have varying floating point precision and range depending on which is used.
                //fixed has low precision, usually used for color.
                //half is a little more precise
                //float is most precise.
                fixed4 col = _Color; //or fixed3, fixed2, it determines the number of values. so fixed4 is a Vector4.
                return col;
            }
            ENDCG // this is the end of the 'meat' of the shader.
        }
    }
}
