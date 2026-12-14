using UnityEngine;

public class Jogo : MonoBehaviour
{
    readonly Travessia jogo = new Travessia();
    readonly TelaUnity tela = new TelaUnity();
    readonly AudioClip[] sons = new AudioClip[5];
    AudioSource musica, efeitos;
    Animator jogador, guarda;
    bool salto;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Abrir()
    {
        if (FindFirstObjectByType<Jogo>() == null) new GameObject("Travessia").AddComponent<Jogo>();
    }

    Animator Animar(string nome)
    {
        var objeto = new GameObject(nome);
        objeto.transform.SetParent(transform);
        var animador = objeto.AddComponent<Animator>();
        animador.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(nome);
        animador.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        return animador;
    }

    void Start()
    {
        Time.fixedDeltaTime = 1f/60;
        if (Camera.main == null) new GameObject("Câmera").AddComponent<Camera>();
        if (FindFirstObjectByType<AudioListener>() == null) gameObject.AddComponent<AudioListener>();
        jogador = Animar("AnimadorJogador");
        guarda = Animar("AnimadorInimigo");
        musica = gameObject.AddComponent<AudioSource>();
        efeitos = gameObject.AddComponent<AudioSource>();
        for (int i=0;i<5;i++)
        {
            var dados = Melodia.Criar(i);
            sons[i] = AudioClip.Create("Som "+i,dados.Length,1,22050,false);
            sons[i].SetData(dados,0);
        }
        musica.clip=sons[0];
        musica.loop=true;
        musica.Play();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return)) jogo.Confirmar();
        if (Input.GetKeyDown(KeyCode.Escape) && (jogo.Estado==1 || jogo.Estado==2)) jogo.Estado=3-jogo.Estado;
        if (Input.GetKeyDown(KeyCode.C)) jogo.Cor=(jogo.Cor+1)%4;
        if (Input.GetKeyDown(KeyCode.M)) musica.mute=efeitos.mute=jogo.Mudo=!jogo.Mudo;
        salto |= Input.GetKeyDown(KeyCode.Space);
        if (jogador.runtimeAnimatorController)
        {
            jogador.SetFloat("Velocidade",jogo.Andando?(jogo.Rapido?7:4):0);
            jogador.SetBool("NoChao",jogo.Vertical==0);
            jogador.SetBool("Escalando",jogo.Subindo);
        }
    }

    void FixedUpdate()
    {
        int lado=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
        int cima=(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)?1:0);
        jogo.Atualizar(lado,cima,salto,Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift));
        salto=false;
        if (jogo.Som!=0) efeitos.PlayOneShot(sons[jogo.Som]);
        jogo.Som=0;
    }

    void OnGUI()
    {
        if (Event.current.type!=EventType.Repaint || !jogador) return;
        float escala=Mathf.Min(Screen.width/320f,Screen.height/180f);
        GUI.color=Color.black;
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-320*escala)/2,(Screen.height-180*escala)/2,0),Quaternion.identity,new Vector3(escala,escala,1));
        GUI.BeginGroup(new Rect(0,0,320,180));
        tela.Oscilacao=Mathf.RoundToInt((jogador.transform.localScale.y-1)*18);
        tela.Patrulha=Mathf.RoundToInt((guarda.transform.localScale.y-1)*20);
        tela.Desenhar(jogo);
        GUI.EndGroup();
        GUI.color=Color.white;
        GUI.matrix=Matrix4x4.identity;
    }
}

class TelaUnity : Paisagem
{
    GUIStyle estilo;
    static Color32 Cor(int valor) { return new Color32((byte)(valor>>16),(byte)(valor>>8),(byte)valor,255); }
    public override void Bloco(int x,int y,int l,int a,int cor)
    {
        GUI.color=Cor(cor);
        GUI.DrawTexture(new Rect(x,y,l,a),Texture2D.whiteTexture);
    }
    public override void Texto(int x,int y,string frase,int tamanho,int cor)
    {
        if (estilo==null) estilo=new GUIStyle(GUI.skin.label){padding=new RectOffset(),fontStyle=FontStyle.Bold};
        estilo.fontSize=tamanho;
        estilo.normal.textColor=Cor(cor);
        GUI.color=Color.white;
        GUI.Label(new Rect(x,y,320-x,24),frase,estilo);
    }
}
