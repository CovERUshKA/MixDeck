[English](../../README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · **Português (BR)** · [Українська](README.uk.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# MixDeck

Toque músicas e efeitos sonoros junto com a sua voz no **Windows 10 ou 11 x64**. Selecione no jogo ou chat de voz o mesmo microfone que você usa no MixDeck. O efeito de áudio MixDeckMic já vem no aplicativo e dispensa cabos virtuais.

- **[MixDeck-Setup.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Setup.exe)** — Instalador recomendado com .NET incluído.
- [MixDeck-Standalone.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Standalone.exe) — Versão portátil com .NET incluído.
- [MixDeck.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck.exe) — Versão portátil menor. Requer o [.NET 10 Desktop Runtime x64](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

Escolha a pasta do `MixDeck.exe` no assistente. Ele cria um atalho no menu Iniciar e, se quiser, outro na área de trabalho.

Para atualizar a versão MSI, baixe o `MixDeck-Setup.msi` manualmente no [GitHub Releases](https://github.com/CovERUshKA/MixDeck/releases/latest), feche o MixDeck e execute o arquivo. Para mudar para o `MixDeck-Setup.exe`, desinstale primeiro a versão MSI.

![Biblioteca, player e mixer do MixDeck em inglês](../images/mixdeck.png)

**Aparência.** Escolha o tema no topo do aplicativo ou do site. O monitor segue o sistema, o sol ativa o tema claro e a lua ativa o escuro. Cada aplicativo e o navegador salvam suas próprias escolhas.

## Conecte o microfone e teste o sinal

1. Encerre as chamadas e abra o MixDeck. O MixDeck inicia em inglês. No topo da janela, clique em **English** e escolha **Português (BR)**.
2. Selecione o microfone e clique em **Conectar microfone → Conectar**. Se você usa o WO Mic, conecte o celular primeiro.
3. O Windows vai pedir permissão de administrador e interromper o áudio por alguns segundos. O módulo não tem assinatura digital. Só autorize se confiar no arquivo e na origem dele.
4. Clique em **Testar sinal → Testar**. O teste dura cerca de dois segundos. Quem estiver no chat poderá ouvir o tom mesmo com o envio desativado. Nenhuma gravação é salva.
5. Escolha o mesmo microfone no chat. Arraste arquivos de áudio para a biblioteca, ative **Enviar ao microfone**, ajuste **Música no microfone** para 20% e clique em ▶. Em **Reprodução local**, ajuste o que você ouve nos fones.

## Troque de faixa sem sair do jogo

Clique duas vezes em uma faixa para ouvi-la desde o início. Quando você inicia outra faixa, a anterior para de tocar. Use **Espaço** para pausar ou continuar e clique na forma de onda para pular para outro trecho.

![Atribuição de um atalho a uma faixa no MixDeck](../images/hotkeys.png)

Clique no botão de teclado ao lado da duração, pressione uma tecla ou combinação e clique em **Salvar**. O atalho reinicia a faixa mesmo com o MixDeck minimizado. As nove primeiras faixas recebem os atalhos de **Ctrl+Alt+1** a **Ctrl+Alt+9** por padrão. Você pode trocar esses atalhos e criar outros para as demais faixas. A cor laranja indica um conflito. Para parar a música, use **Ctrl+Alt+0** ou **Esc** na janela do player.

## Como uso o microfone do celular com o VoxLane?

Selecione o mesmo microfone com o efeito MixDeckMic (APO) no [VoxLane](https://coverushka.github.io/VoxLane/), no MixDeck 1.3.0 ou posterior e no chat. No MixDeck, ative “Enviar ao microfone” e “Atenuação automática”. O MixDeck usa a voz processada pelo VoxLane para baixar o volume da música quando você fala.

[SharedMic SDK](https://github.com/CovERUshKA/VoxLane/tree/main/SDK)

## Compatibilidade e privacidade

- O MixDeck se conecta a um microfone por vez. O driver precisa aceitar os aprimoramentos de áudio do Windows e ter espaço para o efeito. O MixDeck preserva os efeitos existentes.
- A captura sem processamento e o modo exclusivo podem ignorar o efeito. Se a música ficar cortando, verifique a supressão de ruído e o controle automático de ganho do chat.
- Ao pausar ou parar a música, sua voz volta ao volume normal. Para silenciar o microfone, use a opção do próprio chat.

## Antes de remover o MixDeck

Se o VoxLane ou outro aplicativo ainda usar o efeito, mantenha-o conectado. Se não precisar mais dele, clique em **Microfone → ⚙ → Desconectar** e confirme a solicitação do Windows. Espere o áudio voltar antes de fechar o MixDeck. Desinstale o aplicativo nas configurações do Windows ou exclua o EXE portátil.

## Novidades da versão 1.2.0

- **Microfone → Diagnóstico** verifica as configurações sem gravar nem enviar um tom de teste. Para confirmar que o áudio chega à entrada, clique em **Testar sinal** separadamente.
- No **Mixer**, clique em **Atenuação automática** para ajustar o limiar de voz e a porcentagem de redução. Ative a função com a chave à direita. Quando você fala, o volume da música diminui para os outros participantes e continua igual nos seus fones.
- Se ainda usa o módulo da versão 1.1, clique em **Atualizar módulo** fora de uma chamada. A atualização exige permissão de administrador e reinicia o serviço de áudio do Windows.
- No topo da janela, clique em **Verificar atualizações** para iniciar uma busca manual e abrir **Atualizações**. Lá você pode desativar as **Verificações automáticas**. Por padrão, o MixDeck consulta o GitHub Releases a cada inicialização e a cada 6 horas.
- A nova versão instalada e as duas portáteis podem ser atualizadas pelo aplicativo. O instalador mantém a pasta escolhida. Quando há uma versão nova, o botão no canto superior direito passa a exibir o número **vX.Y.Z** em destaque. Clique nele e escolha **Baixar → Instalar e reiniciar**. O download e a instalação só começam quando você os solicita.

Consulte a [Wiki](../../wiki/Home.md) para ver os formatos compatíveis, ajustar o mixer e resolver problemas comuns.
