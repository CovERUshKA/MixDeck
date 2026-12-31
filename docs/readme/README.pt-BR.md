[English](../../README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · **Português (BR)** · [Українська](README.uk.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# MixDeck

Toque músicas e efeitos sonoros junto com a sua voz no **Windows 10 ou 11 x64**. Selecione no jogo ou chat de voz o mesmo microfone que você usa no MixDeck. O efeito de áudio MixDeckMic já vem no aplicativo e dispensa cabos virtuais.

**[Baixar MixDeck-Standalone.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Standalone.exe)** com .NET incluído · [MixDeck.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck.exe) para quem já tem o .NET Desktop Runtime 10 x64.

![Biblioteca, player e mixer do MixDeck em inglês](../images/mixdeck.png)

## Conecte o microfone e teste o sinal

1. Encerre as chamadas e abra o EXE. O MixDeck inicia em inglês. No topo da janela, clique em **English** e escolha **Português (BR)**.
2. Selecione o microfone e clique em **Conectar microfone → Conectar**. Se você usa o WO Mic, conecte o celular primeiro.
3. O Windows vai pedir permissão de administrador e interromper o áudio por alguns segundos. O módulo não tem assinatura digital. Só autorize se confiar no arquivo e na origem dele.
4. Clique em **Testar sinal → Testar**. O teste dura cerca de dois segundos. Quem estiver no chat poderá ouvir o tom mesmo com o envio desativado. Nenhuma gravação é salva.
5. Escolha o mesmo microfone no chat. Arraste arquivos de áudio para a biblioteca, ative **Enviar ao microfone**, ajuste **Música no microfone** para 20% e clique em ▶. Em **Reprodução local**, ajuste o que você ouve nos fones.

## Troque de faixa sem sair do jogo

Clique duas vezes em uma faixa para ouvi-la desde o início. Quando você inicia outra faixa, a anterior para de tocar. Use **Espaço** para pausar ou continuar e clique na forma de onda para pular para outro trecho.

![Atribuição de um atalho a uma faixa no MixDeck](../images/hotkeys.png)

Clique no botão de teclado ao lado da duração, pressione uma tecla ou combinação e clique em **Salvar**. O atalho reinicia a faixa mesmo com o MixDeck minimizado. As nove primeiras faixas recebem os atalhos de **Ctrl+Alt+1** a **Ctrl+Alt+9** por padrão. Você pode trocar esses atalhos e criar outros para as demais faixas. A cor laranja indica um conflito. Para parar a música, use **Ctrl+Alt+0** ou **Esc** na janela do player.

## Compatibilidade e privacidade

- O MixDeck se conecta a um microfone por vez. O driver precisa aceitar os aprimoramentos de áudio do Windows e ter espaço para o efeito. O MixDeck preserva os efeitos existentes.
- A captura sem processamento e o modo exclusivo podem ignorar o efeito. Se a música ficar cortando, verifique a supressão de ruído e o controle automático de ganho do chat.
- Ao pausar ou parar a música, sua voz volta ao volume normal. Para silenciar o microfone, use a opção do próprio chat.

## Antes de atualizar ou remover o MixDeck

Guarde o EXE usado para conectar o módulo. Abra esse mesmo arquivo, clique em **Microfone → ⚙ → Desconectar** e confirme a solicitação do Windows. Espere o áudio voltar antes de fechar o MixDeck e trocar ou excluir o EXE. Se você só apagar o arquivo, o efeito continuará registrado.

Consulte a [Wiki](../../wiki/Home.md) para ver os formatos compatíveis, ajustar o mixer e resolver problemas comuns.
