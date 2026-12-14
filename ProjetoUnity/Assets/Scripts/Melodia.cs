using System;

public static class Melodia
{
    public static float[] Criar(int efeito)
    {
        int[] notas={220,330,440,494,392,330,294,247,262,392,523,494,440,392,330,294};
        float[] amostras=new float[efeito==0?176400:8820];
        for(int i=0;i<amostras.Length;i++)
        {
            double tempo=i/22050.0;
            double frequencia=efeito==0?notas[i/11025]:efeito==1?320+tempo*750:efeito==2?880:efeito==3?140:660+220*(i/2940);
            double volume=efeito==0?.065*(1-i%11025/11025.0):.19*(1-i/8820.0);
            amostras[i]=(float)(Math.Sin(tempo*6.283185*frequencia)*volume);
        }
        return amostras;
    }
}
