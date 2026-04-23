using MelonLoader;
using UnityEngine;
using Il2Cpp;

[assembly: MelonInfo(typeof(DataCenterTrainer.Main), "Data Center Trainer", "1.1.0", "")]
[assembly: MelonGame(null, null)]

namespace DataCenterTrainer
{
    public class Main : MelonMod
    {
        private bool exibirMenu = false;
        private float dinheiroAtual = 0;

        public override void OnGUI()
        {
            // Detecta INSERT para abrir/fechar
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Insert)
            {
                exibirMenu = !exibirMenu;

                if (exibirMenu)
                {
                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;
                }
                else
                {
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.Locked;
                }
            }

            if (!exibirMenu) return;

            // Força o mouse a ficar livre enquanto o menu estiver aberto
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            // JANELA DO MENU (Aumentei o tamanho para ficar melhor)
            GUI.Box(new Rect(50, 50, 300, 250), "<b>=== DATA CENTER TRAINER ===</b>");

            // EXIBE O DINHEIRO QUE VOCÊ QUER SETAR
            GUI.Label(new Rect(70, 80, 260, 20), $"Valor selecionado: <color=green>${dinheiroAtual}</color>");

            // BOTÕES DE ADICIONAR (Em vez de digitar)
            if (GUI.Button(new Rect(70, 110, 120, 30), "+ $1,000")) { dinheiroAtual += 1000; }
            if (GUI.Button(new Rect(200, 110, 120, 30), "+ $10,000")) { dinheiroAtual += 10000; }
            if (GUI.Button(new Rect(70, 150, 120, 30), "+ $100,000")) { dinheiroAtual += 100000; }
            if (GUI.Button(new Rect(200, 150, 120, 30), "ZERAR")) { dinheiroAtual = 0; }

            // BOTÃO PRINCIPAL PARA APLICAR NO JOGO
            GUI.backgroundColor = Color.green;
            if (GUI.Button(new Rect(70, 200, 250, 40), "<b>APLICAR DINHEIRO AGORA</b>"))
            {
                AplicarCheat();
            }
            GUI.backgroundColor = Color.white;

            GUI.Label(new Rect(70, 250, 250, 20), "<color=yellow>Aperte INSERT para voltar ao jogo</color>");
        }

        private void AplicarCheat()
        {
            try
            {
                var player = Object.FindObjectOfType<Player>();
                if (player != null)
                {
                    player.money += dinheiroAtual;
                    MelonLogger.Msg($"Dinheiro definido para: {dinheiroAtual}");
                    dinheiroAtual = 0;
                }
                else
                {
                    MelonLogger.Error("Objeto Player não encontrado! Entre no save primeiro.");
                }
            }
            catch (System.Exception e)
            {
                MelonLogger.Error("Erro: " + e.Message);
            }
        }
    }
}