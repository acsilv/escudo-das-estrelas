using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;
using System.Media;

class Tela : Paisagem
{
    public Graphics Desenho;
    Dictionary<int,SolidBrush> pinceis=new Dictionary<int,SolidBrush>();
    Dictionary<int,Font> fontes=new Dictionary<int,Font>();
    SolidBrush Pincel(int cor)
    {
        if(!pinceis.ContainsKey(cor)) pinceis[cor]=new SolidBrush(Color.FromArgb(cor|unchecked((int)0xff000000)));
        return pinceis[cor];
    }
    public override void Bloco(int x,int y,int l,int a,int cor) { Desenho.FillRectangle(Pincel(cor),x,y,l,a); }
    public override void Texto(int x,int y,string frase,int tamanho,int cor)
    {
        if(!fontes.ContainsKey(tamanho)) fontes[tamanho]=new Font("Arial",tamanho,FontStyle.Bold,GraphicsUnit.Pixel);
        Desenho.DrawString(frase,fontes[tamanho],Pincel(cor),x,y);
    }
}

class Janela : Form
{
    Travessia jogo=new Travessia();
    Tela tela=new Tela();
    HashSet<Keys> teclas=new HashSet<Keys>();
    Timer relogio=new Timer();
    bool salto;
    SoundPlayer[] sons=new SoundPlayer[5];
    DateTime retorno;

    [STAThread]
    static void Main() { Application.Run(new Janela()); }

    public Janela()
    {
        Text="Escudo das Estrelas";
        ClientSize=new Size(960,540);
        StartPosition=FormStartPosition.CenterScreen;
        DoubleBuffered=true;
        BackColor=Color.Black;
        for(int i=0;i<5;i++)
        {
            float[] dados=Melodia.Criar(i);
            MemoryStream fluxo=new MemoryStream();
            BinaryWriter gravador=new BinaryWriter(fluxo);
            gravador.Write("RIFF".ToCharArray()); gravador.Write(36+dados.Length*2);
            gravador.Write("WAVEfmt ".ToCharArray()); gravador.Write(16);
            gravador.Write((short)1); gravador.Write((short)1); gravador.Write(22050); gravador.Write(44100);
            gravador.Write((short)2); gravador.Write((short)16); gravador.Write("data".ToCharArray());
            gravador.Write(dados.Length*2);
            foreach(float valor in dados) gravador.Write((short)(valor*32767));
            fluxo.Position=0;
            sons[i]=new SoundPlayer(fluxo);
            sons[i].Load();
        }
        relogio.Interval=16;
        relogio.Tick+=Avancar;
        relogio.Start();
    }

    bool Pressionada(Keys a,Keys b) { return teclas.Contains(a)||teclas.Contains(b); }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if(!teclas.Add(e.KeyCode)) return;
        switch(e.KeyCode)
        {
            case Keys.Enter: jogo.Confirmar(); break;
            case Keys.Space: salto=true; break;
            case Keys.Escape: if(jogo.Estado==1) jogo.Estado=2; else if(jogo.Estado==2) jogo.Confirmar(); break;
            case Keys.C: jogo.Cor=(jogo.Cor+1)%4; break;
            case Keys.M: jogo.Mudo=!jogo.Mudo; sons[0].Stop(); retorno=DateTime.MinValue; break;
        }
    }

    protected override void OnKeyUp(KeyEventArgs e) { teclas.Remove(e.KeyCode); }
    protected override void OnDeactivate(EventArgs e)
    {
        teclas.Clear();
        if(jogo.Estado==1) jogo.Estado=2;
        base.OnDeactivate(e);
    }

    void Avancar(object origem,EventArgs dados)
    {
        int lado=(Pressionada(Keys.D,Keys.Right)?1:0)-(Pressionada(Keys.A,Keys.Left)?1:0);
        int cima=(Pressionada(Keys.W,Keys.Up)?1:0)-(Pressionada(Keys.S,Keys.Down)?1:0);
        jogo.Atualizar(lado,cima,salto,teclas.Contains(Keys.ShiftKey));
        salto=false;
        if(!jogo.Mudo && jogo.Som!=0) { sons[jogo.Som].Play(); retorno=DateTime.Now.AddMilliseconds(410); }
        else if(!jogo.Mudo && DateTime.Now>=retorno) { sons[0].PlayLooping(); retorno=DateTime.MaxValue; }
        jogo.Som=0;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        float escala=Math.Min(ClientSize.Width/320f,ClientSize.Height/180f);
        if(escala<=0) return;
        e.Graphics.TranslateTransform((ClientSize.Width-320*escala)/2,(ClientSize.Height-180*escala)/2);
        e.Graphics.ScaleTransform(escala,escala);
        e.Graphics.SetClip(new Rectangle(0,0,320,180));
        tela.Desenho=e.Graphics;
        tela.Desenhar(jogo);
    }
}
