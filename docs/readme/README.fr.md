[English](../../README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Español](README.es.md) · **Français** · [Português (BR)](README.pt-BR.md) · [Українська](README.uk.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# MixDeck

Ajoutez de la musique et des effets sonores à votre voix sous **Windows 10 ou 11 x64**. Dans votre jeu ou votre chat vocal, sélectionnez le même micro que dans MixDeck. L’effet audio MixDeckMic est intégré à l’application et fonctionne sans câble virtuel.

- **[MixDeck-Setup.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Setup.exe)** — Programme d’installation recommandé avec .NET inclus.
- [MixDeck-Standalone.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Standalone.exe) — Version portable avec .NET inclus.
- [MixDeck.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck.exe) — Version portable allégée. Nécessite [.NET 10 Desktop Runtime x64](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

Choisissez le dossier de `MixDeck.exe` dans l’assistant. Il ajoute un raccourci au menu Démarrer et, si vous le souhaitez, un autre sur le Bureau.

Pour mettre à jour une installation MSI, téléchargez manuellement `MixDeck-Setup.msi` depuis [GitHub Releases](https://github.com/CovERUshKA/MixDeck/releases/latest), fermez MixDeck et lancez le fichier. Pour passer à `MixDeck-Setup.exe`, désinstallez d’abord la version MSI.

![Bibliothèque, lecteur et mixage dans l’interface anglaise de MixDeck](../images/mixdeck.png)

**Apparence.** Choisissez le thème en haut de l’application ou du site. L’écran suit le système, le soleil active le thème clair et la lune le thème sombre. Chaque application et le navigateur enregistrent leur propre choix.

## Connecter le micro et tester le signal

1. Terminez vos appels et ouvrez MixDeck. MixDeck démarre en anglais. En haut de la fenêtre, choisissez **English → Français**.
2. Sélectionnez votre micro, puis cliquez sur **Connecter le micro → Connecter**. Si vous utilisez WO Mic, connectez d’abord votre téléphone.
3. Windows demande les droits d’administrateur et interrompt le son pendant quelques secondes. Le module n’a pas de signature numérique. Acceptez uniquement si vous avez confiance dans le fichier et sa provenance.
4. Cliquez sur **Tester le signal → Tester**. Le test dure environ deux secondes. Les participants à un chat vocal peuvent entendre le son du test même si l’envoi au micro est désactivé. MixDeck ne conserve aucun enregistrement.
5. Sélectionnez le même micro dans votre chat vocal. Déposez des fichiers audio dans la bibliothèque, activez **Envoyer au micro**, réglez **Musique dans le micro** sur 20 % et cliquez sur ▶. Réglez séparément le son du casque dans **Écoute locale**.

## Changer de piste en plein jeu

Double-cliquez sur une piste pour la lire depuis le début. Le lancement d’une autre piste arrête la précédente. Appuyez sur **Espace** pour suspendre ou reprendre la lecture. Cliquez sur la forme d’onde pour écouter directement le passage voulu.

![Attribution d’un raccourci à une piste dans MixDeck](../images/hotkeys.png)

Cliquez sur l’icône du clavier à côté de la durée, appuyez sur une touche ou une combinaison, puis cliquez sur **Enregistrer**. Le raccourci relance la piste depuis le début, même quand MixDeck est réduit. Les neuf premières pistes reçoivent par défaut les raccourcis **Ctrl+Alt+1** à **Ctrl+Alt+9**. Vous pouvez les modifier et en attribuer aux autres pistes. Le bouton devient orange en cas de conflit. Pour arrêter la lecture, utilisez **Ctrl+Alt+0** ou appuyez sur **Échap** dans le lecteur.

## Comment utiliser le micro de mon téléphone avec VoxLane ?

Sélectionnez le même micro avec l’effet MixDeckMic (APO) dans [VoxLane](https://coverushka.github.io/VoxLane/), dans MixDeck 1.3.0 ou version ultérieure et dans le chat vocal. Activez « Envoyer au micro » et « Atténuation auto » dans MixDeck. MixDeck se base sur la voix traitée par VoxLane pour baisser la musique quand vous parlez.

[SharedMic SDK](https://github.com/CovERUshKA/VoxLane/tree/main/SDK)

## Compatibilité et confidentialité

- MixDeck se connecte à un seul micro à la fois. Le pilote doit prendre en charge les améliorations audio de Windows et disposer d’un emplacement libre pour l’effet. MixDeck conserve les effets existants.
- La capture brute et le mode exclusif peuvent contourner l’effet. Si la musique se coupe, vérifiez la suppression du bruit et le contrôle automatique du gain du chat vocal.
- Votre voix retrouve son volume habituel dès que vous suspendez ou arrêtez la lecture. Pour couper le micro, utilisez la commande du chat vocal.

## Avant de supprimer MixDeck

Si VoxLane ou une autre application utilise encore l’effet, laissez-le connecté. Si vous n’en avez plus besoin, choisissez **Micro → ⚙ → Déconnecter** et confirmez la demande de Windows. Attendez le retour du son avant de fermer MixDeck. Désinstallez l’application dans les paramètres de Windows ou supprimez l’EXE portable.

## Nouveautés de la version 1.2.0

- **Micro → Diagnostic** vérifie les réglages sans enregistrer de son ni envoyer de signal de test. Pour confirmer que le son parvient à l’entrée, cliquez séparément sur **Tester le signal**.
- Dans **Mixage**, cliquez sur **Atténuation auto** pour régler le seuil de détection de la voix et le pourcentage de réduction. Activez la fonction avec l’interrupteur à droite. Quand vous parlez, le volume de la musique baisse pour vos interlocuteurs et reste inchangé dans votre casque.
- Si vous utilisez encore le module de la version 1.1, cliquez sur **Mettre à jour le module** en dehors d’un appel. Cette opération requiert les droits d’administrateur et redémarre le service audio de Windows.
- En haut de la fenêtre, cliquez sur **Vérifier les mises à jour** pour lancer une recherche manuelle et ouvrir **Mises à jour**. Vous pouvez y désactiver les **Vérifications automatiques**. Par défaut, MixDeck consulte GitHub Releases à chaque démarrage et toutes les 6 heures.
- La nouvelle version installée et les deux versions portables se mettent à jour depuis l’application. Le dossier d’installation reste le même. Lorsqu’une nouvelle version est disponible, un bouton coloré portant le numéro **vX.Y.Z** remplace celui de la recherche en haut à droite. Cliquez dessus, puis choisissez **Télécharger → Installer et redémarrer**. Le téléchargement et l’installation démarrent uniquement à votre demande.

Consultez le [Wiki](../../wiki/Home.md) pour connaître les formats pris en charge, régler le mixage et résoudre les problèmes courants.
