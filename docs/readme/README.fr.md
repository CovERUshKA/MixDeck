[English](../../README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Español](README.es.md) · **Français** · [Português (BR)](README.pt-BR.md) · [Українська](README.uk.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# MixDeck

Ajoutez de la musique et des effets sonores à votre voix sous **Windows 10 ou 11 x64**. Dans votre jeu ou votre chat vocal, sélectionnez le même micro que dans MixDeck. L’effet audio MixDeckMic est intégré à l’application et fonctionne sans câble virtuel.

**[Télécharger MixDeck-Standalone.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Standalone.exe)** avec .NET inclus · [MixDeck.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck.exe) si vous avez déjà installé .NET Desktop Runtime 10 x64.

![Bibliothèque, lecteur et mixage dans l’interface anglaise de MixDeck](../images/mixdeck.png)

## Connecter le micro et tester le signal

1. Terminez vos appels et ouvrez le fichier EXE. MixDeck démarre en anglais. En haut de la fenêtre, choisissez **English → Français**.
2. Sélectionnez votre micro, puis cliquez sur **Connecter le micro → Connecter**. Si vous utilisez WO Mic, connectez d’abord votre téléphone.
3. Windows demande les droits d’administrateur et interrompt le son pendant quelques secondes. Le module n’a pas de signature numérique. Acceptez uniquement si vous avez confiance dans le fichier et sa provenance.
4. Cliquez sur **Tester le signal → Tester**. Le test dure environ deux secondes. Les participants à un chat vocal peuvent entendre le son du test même si l’envoi au micro est désactivé. MixDeck ne conserve aucun enregistrement.
5. Sélectionnez le même micro dans votre chat vocal. Déposez des fichiers audio dans la bibliothèque, activez **Envoyer au micro**, réglez **Musique dans le micro** sur 20 % et cliquez sur ▶. Réglez séparément le son du casque dans **Écoute locale**.

## Changer de piste en plein jeu

Double-cliquez sur une piste pour la lire depuis le début. Le lancement d’une autre piste arrête la précédente. Appuyez sur **Espace** pour suspendre ou reprendre la lecture. Cliquez sur la forme d’onde pour écouter directement le passage voulu.

![Attribution d’un raccourci à une piste dans MixDeck](../images/hotkeys.png)

Cliquez sur l’icône du clavier à côté de la durée, appuyez sur une touche ou une combinaison, puis cliquez sur **Enregistrer**. Le raccourci relance la piste depuis le début, même quand MixDeck est réduit. Les neuf premières pistes reçoivent par défaut les raccourcis **Ctrl+Alt+1** à **Ctrl+Alt+9**. Vous pouvez les modifier et en attribuer aux autres pistes. Le bouton devient orange en cas de conflit. Pour arrêter la lecture, utilisez **Ctrl+Alt+0** ou appuyez sur **Échap** dans le lecteur.

## Compatibilité et confidentialité

- MixDeck se connecte à un seul micro à la fois. Le pilote doit prendre en charge les améliorations audio de Windows et disposer d’un emplacement libre pour l’effet. MixDeck conserve les effets existants.
- La capture brute et le mode exclusif peuvent contourner l’effet. Si la musique se coupe, vérifiez la suppression du bruit et le contrôle automatique du gain du chat vocal.
- Votre voix retrouve son volume habituel dès que vous suspendez ou arrêtez la lecture. Pour couper le micro, utilisez la commande du chat vocal.

## Avant de supprimer MixDeck

Conservez le fichier EXE qui a servi à connecter le module. Ouvrez ce même fichier, choisissez **Micro → ⚙ → Déconnecter** et confirmez la demande de Windows. Attendez le retour du son avant de fermer MixDeck et de supprimer le fichier EXE. Si vous supprimez uniquement le fichier, l’effet reste enregistré dans Windows.

## Nouveautés de la version 1.2.0

- **Micro → Diagnostic** vérifie les réglages sans enregistrer de son ni envoyer de signal de test. Pour confirmer que le son parvient à l’entrée, cliquez séparément sur **Tester le signal**.
- Dans **Mixage**, cliquez sur **Atténuation auto** pour régler le seuil de détection de la voix et le pourcentage de réduction. Activez la fonction avec l’interrupteur à droite. Quand vous parlez, le volume de la musique baisse pour vos interlocuteurs et reste inchangé dans votre casque.
- Si vous utilisez encore le module de la version 1.1, cliquez sur **Mettre à jour le module** en dehors d’un appel. Cette opération requiert les droits d’administrateur et redémarre le service audio de Windows.
- En haut de la fenêtre, cliquez sur **Vérifier les mises à jour** pour lancer une recherche manuelle et ouvrir **Mises à jour**. Vous pouvez y désactiver les **Vérifications automatiques**. Par défaut, MixDeck consulte GitHub Releases à chaque démarrage et toutes les 6 heures.
- Lorsqu’une nouvelle version est disponible, un bouton coloré portant le numéro **vX.Y.Z** remplace celui de la recherche en haut à droite. Cliquez dessus, puis choisissez **Télécharger → Installer et redémarrer**. Le téléchargement et l’installation démarrent uniquement à votre demande.

Consultez le [Wiki](../../wiki/Home.md) pour connaître les formats pris en charge, régler le mixage et résoudre les problèmes courants.
