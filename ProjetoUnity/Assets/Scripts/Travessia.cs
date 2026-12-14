using System;
using System.Collections.Generic;

public class Travessia
{
    public static readonly string[] Nomes = { "CAIS DA LUA", "MINAS DE SAL", "FAROL DO NORTE" };
    public const double Passo = 1.45, Corrida = 2.35, Impulso = 5.1;
    public int Fase, Vidas, Pontos, Estado, Tempo, Cor, Som, Protecao;
    public double X, Y, Vertical;
    public bool Esquerda, Subindo, Andando, Rapido, Mudo;
    public List<int[]> Pisos = new List<int[]>(), Escadas = new List<int[]>(), Guardas = new List<int[]>();
    public List<int[]> Pedras = new List<int[]>();
    public int Final, Altura, Total;
    int tolerancia, pedido, parcial;

    public Travessia() { Vidas = 3; Montar(); Estado = 0; }

    void Trecho(int x, int y, int largura, bool pedra, bool guarda)
    {
        Pisos.Add(new[]{x,y,largura});
        if (pedra) Pedras.Add(new[]{x+largura/2,y-13});
        if (guarda) Guardas.Add(new[]{x+largura/2,y,largura/2-10});
        Final = x+largura-22;
        Altura = y;
    }

    void Montar()
    {
        Pisos.Clear();
        Escadas.Clear();
        Guardas.Clear();
        Pedras.Clear();
        Trecho(0,148,100,false,false);
        Trecho(120,135,75,true,false);
        Trecho(215,148,90,false,true);
        Escadas.Add(new[]{280,84,148});
        Trecho(268,84,88,true,false);
        if (Fase == 0) Trecho(380,103,98,true,false);
        if (Fase == 1)
        {
            Trecho(395,106,65,true,true);
            Trecho(495,132,68,true,false);
            Escadas.Add(new[]{546,62,132});
            Trecho(534,62,84,false,false);
            Trecho(657,86,85,true,false);
        }
        if (Fase == 2)
        {
            Trecho(401,99,78,true,true);
            Trecho(528,120,54,true,false);
            Trecho(620,138,88,false,true);
            Escadas.Add(new[]{691,68,138});
            Trecho(680,68,60,true,false);
            Trecho(788,92,63,true,true);
            Trecho(902,110,88,false,false);
        }
        Total = Pedras.Count;
        parcial = Pontos;
        Estado = 1;
        Voltar();
    }

    void Voltar()
    {
        X = 25; Y = 148; Vertical = 0; Protecao = 70;
        Subindo = false; tolerancia = 5; pedido = 0;
    }

    public void Confirmar()
    {
        if (Estado == 2) { Estado = 1; return; }
        if (Estado == 1) return;
        if (Estado == 3) Fase++;
        else if (Estado != 4) { Fase = 0; Pontos = 0; }
        else Pontos = parcial;
        Vidas = 3;
        Montar();
    }

    public int Posicao(int[] g)
    {
        return g[0]+(int)(Math.Sin(Tempo*(.035+Fase*.007)+g[0])*g[2]);
    }

    public void Atualizar(int lado, int cima, bool salto, bool correr)
    {
        if (Estado != 1) return;
        Tempo++;
        if (Protecao>0) Protecao--;
        if (salto) pedido = 6;
        if (lado!=0) Esquerda = lado<0;
        Andando = lado!=0;
        Rapido = correr;
        X = Math.Max(5,Math.Min(Final+16,X+lado*(correr?Corrida:Passo)));
        if (lado!=0) Subindo=false;
        foreach (var e in Escadas)
        {
            if (cima==0 || Math.Abs(X-e[0])>8 || Y<e[1]-.1 || Y>e[2]+1) continue;
            X=e[0]; Subindo=true; Vertical=0;
            Y=Math.Max(e[1],Math.Min(e[2],Y-cima*1.6));
            if (Y==e[1] || Y==e[2]) { Subindo=false; tolerancia=5; }
        }
        if (pedido>0 && (tolerancia>0 || Subindo))
        {
            Subindo=false; Vertical=-Impulso; pedido=tolerancia=0; Som=1;
        }
        if (pedido>0) pedido--;
        if (!Subindo)
        {
            if (tolerancia>0) tolerancia--;
            Vertical=Math.Min(7,Vertical+.32);
            double antes=Y;
            Y+=Vertical;
            foreach (var p in Pisos)
                if (X>=p[0]-3 && X<=p[0]+p[2]+3 && antes<=p[1] && Y>=p[1])
                { Y=p[1]; Vertical=0; tolerancia=5; }
        }
        for (int i=Pedras.Count-1;i>=0;i--)
            if (Math.Abs(X-Pedras[i][0])<9 && Math.Abs(Y-8-Pedras[i][1])<12)
            { Pedras.RemoveAt(i); Pontos+=100; Som=2; }
        bool dano=Y>195;
        foreach(var g in Guardas)
            if (Protecao==0 && Math.Abs(X-Posicao(g))<10 && Y>g[1]-11 && Y<g[1]+14) dano=true;
        if (dano)
        {
            Som=3;
            if (--Vidas==0) Estado=4;
            else Voltar();
        }
        else if (Math.Abs(X-Final)<12 && Math.Abs(Y-Altura)<6 && Pedras.Count==0)
        { Estado=Fase==2?5:3; Pontos+=250; Som=4; }
    }
}

