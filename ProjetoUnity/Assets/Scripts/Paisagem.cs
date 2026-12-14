using System;

public abstract class Paisagem
{
    public int Oscilacao, Patrulha;
    public abstract void Bloco(int x,int y,int l,int a,int cor);
    public abstract void Texto(int x,int y,string frase,int tamanho,int cor);
    const int tinta=0x10182e, branco=0xfff4d5, ouro=0xffcd66;
    readonly int[] ceu={0x293967,0x493460,0x193c53};
    readonly int[] luz={0xef957c,0xf57581,0x60d2bf};
    readonly int[] capas={0xff684d,0x56edca,0xffca46,0xd99aff};

    void Disco(int x,int y,int raio,int cor)
    {
        for(int j=-raio;j<=raio;j++)
        {
            int d=(int)Math.Sqrt(raio*raio-j*j);
            Bloco(x-d,y+j,d*2+1,1,cor);
        }
    }

    public void Desenhar(Travessia jogo)
    {
        int f=jogo.Fase, t=jogo.Tempo, c=Math.Max(0,Math.Min(jogo.Final-270,(int)jogo.X-110));
        int capa=capas[jogo.Cor];
        Bloco(0,0,320,180,ceu[f]);
        for(int i=0;i<65;i++) Bloco((i*137+640-c/6)%320,18+i*47%72,1,1,branco);
        Disco(246-c/14,51,21,0xffe1a5);
        for(int i=0;i<3;i++)
        {
            int y=82+i*17;
            Bloco(0,y,320,100,luz[f]);
            for(int x=0;x<320;x+=2)
            {
                double u=x+c*(.12+i*.14);
                int h=18+(int)(12*Math.Sin(u*.054+i)+7*Math.Cos(u*.1));
                Bloco(x,y+10-h,2,h+71,i==0?0x745378:i==1?0x423e65:0x202944);
            }
        }
        for(int i=0;i<12;i++)
        {
            int x=i*73-c/2, y=93+i*19%32;
            Bloco(x,y,17,62,0x19223e);
            Bloco(x+6,y-17,3,18,0x19223e);
            Bloco(x+6,y-18,3,2,ouro);
            for(int j=0;j<3;j++) Bloco(x+3+j*4,y+5,2,4,luz[f]);
        }
        Bloco(0,166,320,14,0x176080);
        for(int i=0;i<40;i++) Bloco((i*97+t/3)%320,166+i*7%14,9,1,0x52baba);
        foreach(var e in jogo.Escadas)
        {
            int x=e[0]-c;
            for(int y=e[1];y<e[2];y+=6) Bloco(x-6,y,12,2,ouro);
            Bloco(x-6,e[1],2,e[2]-e[1],0xb47450);
            Bloco(x+5,e[1],2,e[2]-e[1],0xb47450);
        }
        foreach(var p in jogo.Pisos)
        {
            int x=p[0]-c,y=p[1],l=p[2];
            Bloco(x,y,l,14,tinta);
            Bloco(x,y,l,3,0x87e1c2);
            Bloco(x,y+3,l,3,0x318789);
            for(int i=3;i<l-5;i+=12) Bloco(x+i,y+7,6,3,0x33405b);
        }
        foreach(var p in jogo.Pedras)
        {
            int x=p[0]-c,y=p[1]+(int)(2*Math.Sin(t*.08+p[0]));
            for(int j=-5;j<=5;j++) Bloco(x-4+Math.Abs(j)*4/5,y+j,9-2*(Math.Abs(j)*4/5),1,j<0?branco:ouro);
        }
        foreach(var g in jogo.Guardas)
        {
            int x=jogo.Posicao(g)-c,y=g[1]-8-Patrulha;
            Bloco(x-7,y-4,14,10,tinta);
            Bloco(x-5,y-6,10,9,0xc44356);
            Bloco(x-4,y-3,8,3,0xffbe71);
            for(int i=-1;i<=1;i+=2) Bloco(x+i*5-1,y+4,3,2+(t/7+(i+1)/2)%2*2,tinta);
        }
        int farol=jogo.Final-c, baseY=jogo.Altura;
        Bloco(farol-5,baseY-33,10,33,branco);
        Bloco(farol-5,baseY-19,10,7,0xe45848);
        Bloco(farol-8,baseY-36,16,5,tinta);
        Disco(farol,baseY-40,5,jogo.Pedras.Count==0?ouro:0x758399);
        int px=(int)jogo.X-c,py=(int)jogo.Y-Oscilacao,direcao=jogo.Esquerda?-1:1;
        if(jogo.Protecao%8<5 || jogo.Protecao==0)
        {
            int passo=jogo.Subindo || jogo.Andando?(t/(jogo.Rapido?4:7))%2*3:0;
            Bloco(px-5,py-11,10,9,tinta);
            Bloco(px-4,py-4,3,4-passo,branco);
            Bloco(px+1,py-4,3,1+passo,branco);
            Bloco(px-5,py-12,10,6,capa);
            Bloco(px-(direcao>0?12:0),py-11+passo/2,12,3,capa);
            Disco(px,py-15,6,branco);
            Bloco(px-4+direcao*2,py-17,9,5,tinta);
            Bloco(px+direcao*4,py-16,2,2,0x68e8df);
        }
        Bloco(0,0,320,17,tinta);
        Texto(6,4,(f+1)+"  "+Travessia.Nomes[f],8,branco);
        Texto(124,4,"VIDAS "+jogo.Vidas+"    LUZ "+(jogo.Total-jogo.Pedras.Count)+"/"+jogo.Total+"    "+jogo.Pontos+" PTS",8,ouro);
        if(jogo.Estado==1)
        {
            if(jogo.X<95) Texto(12,24,"A/D  MOVER     SHIFT  CORRER     ESPAÇO  PULAR",8,branco);
            else if(jogo.X>245 && jogo.X<310) Texto(96,24,"W / S   USAR ESCADA",8,branco);
            else if(jogo.X>jogo.Final-45 && jogo.Pedras.Count>0) Texto(80,24,"RECOLHA TODAS AS LUZES",8,ouro);
            return;
        }
        string[] titulos={"ESCUDO DAS ESTRELAS","","PAUSA","FAROL ACESO","LUZES APAGADAS","COSTA ILUMINADA"};
        string[] acoes={"ENTER   INICIAR","","ENTER   CONTINUAR","ENTER   PRÓXIMA ILHA","ENTER   TENTAR DE NOVO","ENTER   JOGAR DE NOVO"};
        Bloco(23,42,274,99,tinta);
        Bloco(23,42,274,2,capa);
        Texto(36,52,titulos[jogo.Estado],16,branco);
        Texto(36,78,jogo.Estado==0?"Leve as luzes perdidas aos três faróis.":"Pontos  "+jogo.Pontos+"     Ilha  "+(f+1)+"/3",10,branco);
        Texto(36,99,acoes[jogo.Estado],10,ouro);
        Texto(36,121,"C   COR DA CAPA      M   SOM "+(jogo.Mudo?"OFF":"ON"),8,capa);
    }
}

