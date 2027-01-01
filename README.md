

<div align="center">



\# 🏗️ GTR 92 CLASSIFIER



\### Application de classification géotechnique des sols



\*\*Un outil simple pour automatiser la classification des sols selon le guide GTR 92.\*\*



<br>



!\[C#](https://img.shields.io/badge/C%23-.NET%2010-512BD4?style=for-the-badge\&logo=csharp\&logoColor=white)

!\[WPF](https://img.shields.io/badge/Interface-WPF-0078D4?style=for-the-badge\&logo=windows\&logoColor=white)

!\[Platform](https://img.shields.io/badge/Platform-Windows-0078D4?style=for-the-badge\&logo=windows\&logoColor=white)

!\[Status](https://img.shields.io/badge/Status-In%20Development-orange?style=for-the-badge)



</div>



\---



\## 📌 Présentation



\*\*GTR 92 Classifier\*\* est une application de bureau développée en \*\*C# avec WPF et .NET 10\*\*.



Elle permet de réaliser automatiquement une classification géotechnique des sols à partir des résultats des essais granulométriques, physiques et mécaniques.



L'objectif est de simplifier l'application des critères du \*\*Guide des Terrassements Routiers (GTR 92)\*\* et de faciliter l'interprétation des résultats géotechniques.



\---



\## 📑 Sommaire



\- \[Fonctionnalités](#-fonctionnalités)

\- \[Classification des sols](#-classification-des-sols)

\- \[Paramètres utilisés](#-paramètres-utilisés)

\- \[Technologies](#-technologies-utilisées)

\- \[Installation](#-installation-et-exécution)

\- \[Structure du projet](#-structure-du-projet)

\- \[Utilisation](#-utilisation-de-lapplication)

\- \[Remarque](#-remarque)



\---



\## ✨ Fonctionnalités



\- Classification automatique des sols selon le GTR 92.

\- Analyse des caractéristiques granulométriques.

\- Prise en compte des paramètres physiques et mécaniques.

\- Classification jusqu'au troisième niveau pour les classes A, B et D.

\- Classification jusqu'au deuxième niveau pour la classe C.

\- Affichage automatique du résultat.

\- Interface graphique simple et intuitive.

\- Vérification de la présence des données nécessaires.



\---



\## 🧱 Classification des sols



L'application prend en charge les quatre grandes familles de sols.



<div align="center">



| Classe | Description | Niveau |

|:---:|---|:---:|

| 🟤 \*\*A\*\* | Sols fins | 3 |

| 🟡 \*\*B\*\* | Sols sableux et graveleux avec fines | 3 |

| 🪨 \*\*C\*\* | Sols comportant des éléments grossiers | 2 |

| ⚫ \*\*D\*\* | Sols insensibles à l'eau | 3 |



</div>



\### Classe A — Sols fins



Sous-classes disponibles :



| Sous-classe | Résultats possibles |

|:---:|---|

| A1 | A1th, A1h, A1m, A1s, A1ts |

| A2 | A2th, A2h, A2m, A2s, A2ts |

| A3 | A3th, A3h, A3m, A3s, A3ts |

| A4 | Étude spécifique |



\### Classe B — Sols sableux et graveleux avec fines



| Sous-classe | Résultats possibles |

|:---:|---|

| B1 | B11, B12 |

| B2 | B21, B22 + état hydrique |

| B3 | B31, B32 |

| B4 | B41, B42 + état hydrique |

| B5 | B51, B52 + état hydrique |

| B6 | B6 + état hydrique |



\### Classe C — Sols comportant des éléments grossiers



La classification est réalisée jusqu'au deuxième niveau.



\*\*Résultat : C\*\*



Les subdivisions C1 et C2 ne sont pas détaillées dans cette version.



\### Classe D — Sols insensibles à l'eau



| Sous-classe | Résultats possibles |

|:---:|---|

| D1 | D11, D12 |

| D2 | D21, D22 |

| D3 | D31, D32 |



\---



\## 📊 Paramètres utilisés



\### 01 — Paramètres granulométriques



| Paramètre | Description | Unité |

|:---:|---|:---:|

| Dmax | Diamètre maximal des éléments | mm |

| P80 | Pourcentage passant à 80 µm | % |

| P2 | Pourcentage passant à 2 mm | % |

| P20 | Pourcentage passant à 20 mm | % |



\### 02 — Paramètres physiques



| Paramètre | Description | Unité |

|:---:|---|:---:|

| VBS | Valeur au bleu de méthylène | — |

| IP | Indice de plasticité | % |

| Wn | Teneur en eau naturelle | % |

| WOPN | Teneur en eau à l'optimum Proctor normal | % |



\### 03 — Essais complémentaires



| Paramètre | Description |

|:---:|---|

| IPI | Indice portant immédiat |

| Ic | Indice de consistance |

| FS | Friabilité des sables |

| LA | Coefficient Los Angeles |

| MDE | Micro-Deval en présence d'eau |



\---



\## 🛠️ Technologies utilisées



<div align="center">



| Technologie | Utilisation |

|---|---|

| <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/csharp/csharp-original.svg" width="24"/> C# | Logique de classification |

| <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/dot-net/dot-net-original.svg" width="24"/> .NET 10 | Framework |

| WPF | Interface graphique |

| Visual Studio 2026 | Développement |



</div>



\---



\## 🚀 Installation et exécution



\### Prérequis



\- Windows 10 ou Windows 11.

\- Visual Studio 2026.

\- SDK .NET 10.

\- Charge de travail \*\*Développement Desktop .NET\*\*.



\### Installation



1\. Cloner le dépôt :



&#x20;  ```bash

&#x20;  git clone URL\_DU\_DEPOT

&#x20;  ```



2\. Ouvrir le fichier `GTR92\_Classifier.sln` dans Visual Studio.



3\. Vérifier que le framework cible est `.NET 10`.



4\. Compiler le projet.



5\. Exécuter l'application avec `F5` ou `Ctrl + F5`.



\---



\## 📁 Structure du projet



```text

GTR92\_Classifier/

│

├── App.xaml

├── App.xaml.cs

│

├── MainWindow.xaml

├── MainWindow.xaml.cs

│

├── GTR92\_Classifier.csproj

│

└── README.md

```



| Fichier | Description |

|---|---|

| `App.xaml` | Configuration de l'application |

| `App.xaml.cs` | Point d'entrée |

| `MainWindow.xaml` | Interface graphique |

| `MainWindow.xaml.cs` | Logique de classification |

| `GTR92\_Classifier.csproj` | Configuration du projet |

| `README.md` | Documentation |



\---



\## 🖥️ Utilisation de l'application



1\. Ouvrir l'application.

2\. Introduire les paramètres granulométriques.

3\. Renseigner les paramètres physiques.

4\. Ajouter les résultats des essais complémentaires disponibles.

5\. Cliquer sur \*\*CLASSIFIER LE SOL\*\*.

6\. Consulter le résultat de classification.



Les données nécessaires varient selon la classe étudiée. Si une information indispensable manque, l'application affiche un message pour signaler les paramètres à compléter.



\---



\## ⚠️ Remarque



Cette application constitue un outil d'aide à la classification géotechnique.



Les résultats doivent être vérifiés par rapport aux tableaux, aux seuils et aux conditions d'application du guide GTR 92.



L'interprétation finale doit tenir compte du contexte géotechnique et de l'avis d'un spécialiste.



\---



<div align="center">



\### 🏗️ GTR 92 CLASSIFIER



\*\*Développé avec C# • WPF • .NET 10\*\*



\*Classification géotechnique des sols simplifiée.\*



</div>



