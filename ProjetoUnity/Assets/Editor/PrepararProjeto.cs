using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PrepararProjeto
{
    [MenuItem("Escudo das Estrelas/Preparar projeto")]
    public static void Preparar()
    {
        Directory.CreateDirectory("Assets/Resources");
        Directory.CreateDirectory("Assets/Scenes");
        AssetDatabase.Refresh();
        string caminho = "Assets/Resources/AnimadorJogador.controller";
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(caminho) == null)
        {
            AnimatorController controlador = AnimatorController.CreateAnimatorControllerAtPath(caminho);
            controlador.AddParameter("Velocidade", AnimatorControllerParameterType.Float);
            controlador.AddParameter("NoChao", AnimatorControllerParameterType.Bool);
            controlador.AddParameter("Escalando", AnimatorControllerParameterType.Bool);
            AnimatorStateMachine maquina = controlador.layers[0].stateMachine;
            AnimatorState parado = CriarEstado(maquina, "Parado", new[] { 1f, 1.03f, 1f }, .45f);
            AnimatorState andando = CriarEstado(maquina, "Andando", new[] { 1f, .91f, 1f }, .25f);
            AnimatorState correndo = CriarEstado(maquina, "Correndo", new[] { 1f, .85f, 1f }, .17f);
            AnimatorState pulando = CriarEstado(maquina, "Pulando", new[] { 1f, 1.12f, 1f }, .4f);
            AnimatorState escalando = CriarEstado(maquina, "Escalando", new[] { 1f, .94f, 1f }, .3f);
            maquina.defaultState = parado;
            Ligar(parado, andando, AnimatorConditionMode.Greater, .1f, "Velocidade");
            Ligar(andando, parado, AnimatorConditionMode.Less, .1f, "Velocidade");
            Ligar(andando, correndo, AnimatorConditionMode.Greater, 5.5f, "Velocidade");
            Ligar(correndo, andando, AnimatorConditionMode.Less, 5.5f, "Velocidade");
            Ligar(parado, pulando, AnimatorConditionMode.IfNot, 0, "NoChao");
            Ligar(andando, pulando, AnimatorConditionMode.IfNot, 0, "NoChao");
            Ligar(correndo, pulando, AnimatorConditionMode.IfNot, 0, "NoChao");
            Ligar(pulando, parado, AnimatorConditionMode.If, 0, "NoChao");
            Ligar(parado, escalando, AnimatorConditionMode.If, 0, "Escalando");
            Ligar(andando, escalando, AnimatorConditionMode.If, 0, "Escalando");
            Ligar(escalando, parado, AnimatorConditionMode.IfNot, 0, "Escalando");
            AssetDatabase.SaveAssets();
        }
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Resources/AnimadorInimigo.controller") == null)
        {
            AnimatorController inimigo = AnimatorController.CreateAnimatorControllerAtPath("Assets/Resources/AnimadorInimigo.controller");
            AnimatorStateMachine maquinaInimigo = inimigo.layers[0].stateMachine;
            maquinaInimigo.defaultState = CriarEstado(maquinaInimigo, "Patrulhando", new[] { 1f, 1.09f, 1f }, .55f);
            AssetDatabase.SaveAssets();
        }
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), "Assets/Scenes/Jogo.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Jogo.unity", true) };
        AssetDatabase.Refresh();
        if (!Application.isBatchMode && !exportando)
            EditorUtility.DisplayDialog("Projeto preparado", "Abra Assets/Scenes/Jogo.unity e pressione Play. A fase e os objetos serão criados automaticamente.", "OK");
    }

    private static bool exportando;

    [MenuItem("Escudo das Estrelas/Exportar Windows e ZIP")]
    public static void Exportar()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        exportando = true;
        try
        {
            PlayerSettings.productName = "Escudo das Estrelas";
            PlayerSettings.companyName = "Escudo das Estrelas";
            Preparar();
            string pasta = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Exportacoes", System.DateTime.Now.ToString("yyyyMMdd-HHmmss")));
            Directory.CreateDirectory(pasta);
            string executavel = Path.Combine(pasta, "Escudo.exe");
            var resultado = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/Jogo.unity" }, executavel, BuildTarget.StandaloneWindows64, BuildOptions.None);
            if (resultado.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded || !File.Exists(executavel))
                throw new System.Exception("A exportação falhou. Consulte o Console da Unity.");
            System.IO.Compression.ZipFile.CreateFromDirectory(pasta, pasta + ".zip");
            Debug.Log("Jogo exportado em " + pasta + ".zip");
            if (!Application.isBatchMode) EditorUtility.RevealInFinder(pasta + ".zip");
        }
        finally { exportando = false; }
    }

    private static AnimatorState CriarEstado(AnimatorStateMachine maquina, string nome, float[] escalas, float duracao)
    {
        AnimationClip clipe = new AnimationClip();
        clipe.name = nome;
        clipe.frameRate = 30;
        AnimationCurve curva = new AnimationCurve();
        for (int i = 0; i < escalas.Length; i++) curva.AddKey(i * duracao / (escalas.Length - 1), escalas[i]);
        AnimationUtility.SetEditorCurve(clipe, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.y"), curva);
        AnimationClipSettings configuracao = AnimationUtility.GetAnimationClipSettings(clipe);
        configuracao.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clipe, configuracao);
        AssetDatabase.CreateAsset(clipe, "Assets/Resources/" + nome + ".anim");
        AnimatorState estado = maquina.AddState(nome);
        estado.motion = clipe;
        return estado;
    }

    private static void Ligar(AnimatorState origem, AnimatorState destino, AnimatorConditionMode modo, float limite, string parametro)
    {
        AnimatorStateTransition transicao = origem.AddTransition(destino);
        transicao.hasExitTime = false;
        transicao.duration = .07f;
        transicao.AddCondition(modo, limite, parametro);
    }
}
