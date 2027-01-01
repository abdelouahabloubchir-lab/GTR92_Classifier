
using System;
using System.Windows;

namespace GTR92_Classifier
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnClassifier_Click(object sender, RoutedEventArgs e)
        {
            // =========================
            // 1. LECTURE DES DONNEES
            // =========================

            double dmax, p80, p2 = 0;
            double vbs = 0, ip = 0;
            double wn = 0, wopn = 0;
            double ipi = 0, ic = 0;
            double fs = 0, la = 0, mde = 0;

            if (!double.TryParse(txtDmax.Text, out dmax) ||
                !double.TryParse(txtP80.Text, out p80))
            {
                MessageBox.Show("Veuillez saisir Dmax et P80 correctement.");
                return;
            }

            if (dmax < 0 || p80 < 0 || p80 > 100)
            {
                MessageBox.Show("Valeurs incorrectes.");
                return;
            }

            bool p2Valide = double.TryParse(txtP2.Text, out p2);
            bool vbsValide = double.TryParse(txtVBS.Text, out vbs);
            bool ipValide = double.TryParse(txtIP.Text, out ip);
            bool wnValide = double.TryParse(txtWn.Text, out wn);
            bool wopnValide = double.TryParse(txtWopn.Text, out wopn);
            bool ipiValide = double.TryParse(txtIPI.Text, out ipi);
            bool icValide = double.TryParse(txtIc.Text, out ic);

            bool fsValide = double.TryParse(txtFS.Text, out fs);
            bool laValide = double.TryParse(txtLA.Text, out la);
            bool mdeValide = double.TryParse(txtMDE.Text, out mde);

            bool eauValide = wnValide && wopnValide && wopn > 0;

            double rapport = 0;

            if (eauValide)
                rapport = wn / wopn;

            string resultat = "";

            // =========================
            // 2. CLASSE A
            // =========================

            if (dmax <= 50 && p80 > 35)
            {
                string sousClasse = "";
                string etat = "";

                // Niveau 2

                if (vbsValide)
                {
                    if (vbs <= 2.5)
                        sousClasse = "A1";
                    else if (vbs <= 6)
                        sousClasse = "A2";
                    else if (vbs <= 8)
                        sousClasse = "A3";
                    else
                        sousClasse = "A4";
                }
                else if (ipValide)
                {
                    if (ip <= 12)
                        sousClasse = "A1";
                    else if (ip <= 25)
                        sousClasse = "A2";
                    else if (ip <= 40)
                        sousClasse = "A3";
                    else
                        sousClasse = "A4";
                }

                // Niveau 3 : A1

                if (sousClasse == "A1")
                {
                    if (ipiValide)
                    {
                        if (ipi <= 3) etat = "th";
                        else if (ipi <= 8) etat = "h";
                        else if (ipi <= 25) etat = "m";
                    }

                    if (etat == "" && eauValide)
                    {
                        if (rapport >= 1.25) etat = "th";
                        else if (rapport >= 1.10) etat = "h";
                        else if (rapport >= 0.90) etat = "m";
                        else if (rapport >= 0.70) etat = "s";
                        else etat = "ts";
                    }
                }

                // Niveau 3 : A2

                else if (sousClasse == "A2")
                {
                    if (ipiValide)
                    {
                        if (ipi <= 2) etat = "th";
                        else if (ipi <= 5) etat = "h";
                        else if (ipi <= 15) etat = "m";
                    }

                    if (etat == "" && icValide)
                    {
                        if (ic <= 0.9) etat = "th";
                        else if (ic <= 1.05) etat = "h";
                        else if (ic <= 1.2) etat = "m";
                        else if (ic <= 1.4) etat = "s";
                        else etat = "ts";
                    }

                    if (etat == "" && eauValide)
                    {
                        if (rapport >= 1.30) etat = "th";
                        else if (rapport >= 1.10) etat = "h";
                        else if (rapport >= 0.90) etat = "m";
                        else if (rapport >= 0.70) etat = "s";
                        else etat = "ts";
                    }
                }

                // Niveau 3 : A3

                else if (sousClasse == "A3")
                {
                    if (ipiValide)
                    {
                        if (ipi <= 1) etat = "th";
                        else if (ipi <= 3) etat = "h";
                        else if (ipi <= 10) etat = "m";
                    }

                    if (etat == "" && icValide)
                    {
                        if (ic <= 0.8) etat = "th";
                        else if (ic <= 1.0) etat = "h";
                        else if (ic <= 1.15) etat = "m";
                        else if (ic <= 1.3) etat = "s";
                        else etat = "ts";
                    }

                    if (etat == "" && eauValide)
                    {
                        if (rapport >= 1.40) etat = "th";
                        else if (rapport >= 1.20) etat = "h";
                        else if (rapport >= 0.90) etat = "m";
                        else if (rapport >= 0.70) etat = "s";
                        else etat = "ts";
                    }
                }

                // Niveau 3 : A4

                else if (sousClasse == "A4")
                {
                    etat = "Étude spécifique nécessaire.";
                }

                if (sousClasse == "")
                {
                    resultat = "VBS ou IP nécessaire.";
                }
                else if (sousClasse == "A4")
                {
                    resultat = sousClasse + "\n" + etat;
                }
                else if (etat == "")
                {
                    resultat = sousClasse +
                               "\nDonnées hydriques insuffisantes.";
                }
                else
                {
                    resultat = sousClasse + etat;
                }
            }

            // =========================
            // 3. CLASSE D
            // =========================

            else if (p80 <= 12 &&
                     vbsValide && vbs <= 0.1)
            {
                if (dmax <= 50)
                {
                    if (!p2Valide)
                    {
                        resultat = "Passant à 2 mm nécessaire.";
                    }
                    else if (p2 > 70)
                    {
                        // D1

                        if (!fsValide)
                            resultat = "D1 : FS nécessaire.";
                        else
                            resultat = fs <= 60 ? "D11" : "D12";
                    }
                    else
                    {
                        // D2

                        if (!laValide || !mdeValide)
                        {
                            resultat = "D2 : LA et MDE nécessaires.";
                        }
                        else if (la <= 45 && mde <= 45)
                        {
                            resultat = "D21";
                        }
                        else if (la > 45 && mde > 45)
                        {
                            resultat = "D22";
                        }
                        else
                        {
                            resultat = "D2 : résultats LA/MDE mixtes.";
                        }
                    }
                }
                else
                {
                    // D3

                    if (!laValide || !mdeValide)
                    {
                        resultat = "D3 : LA et MDE nécessaires.";
                    }
                    else if (la <= 45 && mde <= 45)
                    {
                        resultat = "D31";
                    }
                    else if (la > 45 && mde > 45)
                    {
                        resultat = "D32";
                    }
                    else
                    {
                        resultat = "D3 : résultats LA/MDE mixtes.";
                    }
                }
            }

            // =========================
            // 4. CLASSE B
            // =========================

            else if (dmax <= 50 && p80 <= 35)
            {
                string sousClasse = "";
                string etat = "";

                // Niveau 2 : B1 à B4

                if (p80 <= 12)
                {
                    if (!vbsValide)
                    {
                        resultat = "VBS nécessaire pour classer B.";
                    }
                    else if (vbs >= 0.1 && vbs <= 0.2)
                    {
                        if (!p2Valide)
                        {
                            resultat = "Passant à 2 mm nécessaire.";
                        }
                        else
                        {
                            sousClasse = p2 >= 70 ? "B1" : "B3";
                        }
                    }
                    else if (vbs > 0.2)
                    {
                        if (!p2Valide)
                        {
                            resultat = "Passant à 2 mm nécessaire.";
                        }
                        else
                        {
                            sousClasse = p2 > 70 ? "B2" : "B4";
                        }
                    }
                    else
                    {
                        resultat = "Critères B non déterminés.";
                    }
                }

                // Niveau 2 : B5 et B6

                else
                {
                    if (vbsValide)
                    {
                        sousClasse = vbs <= 1.5 ? "B5" : "B6";
                    }
                    else if (ipValide)
                    {
                        sousClasse = ip <= 12 ? "B5" : "B6";
                    }
                    else
                    {
                        resultat = "VBS ou IP nécessaire.";
                    }
                }

                // Niveau 3 : B1

                if (sousClasse == "B1")
                {
                    if (!fsValide)
                    {
                        resultat = "B1 : FS nécessaire.";
                    }
                    else
                    {
                        resultat = fs <= 60 ? "B11" : "B12";
                    }
                }

                // Niveau 3 : B2

                else if (sousClasse == "B2")
                {
                    if (ipiValide)
                    {
                        if (ipi <= 4) etat = "th";
                        else if (ipi <= 8) etat = "h";
                    }

                    if (etat == "" && eauValide)
                    {
                        if (rapport >= 1.25) etat = "th";
                        else if (rapport >= 1.10) etat = "h";
                        else if (rapport >= 0.90) etat = "m";
                        else if (rapport >= 0.50) etat = "s";
                        else etat = "ts";
                    }

                    if (etat == "")
                    {
                        resultat = "B2 : données hydriques insuffisantes.";
                    }
                    else if (!fsValide)
                    {
                        resultat = "B2" + etat + " : FS nécessaire.";
                    }
                    else
                    {
                        resultat = (fs <= 60 ? "B21" : "B22") + etat;
                    }
                }

                // Niveau 3 : B3

                else if (sousClasse == "B3")
                {
                    if (!laValide || !mdeValide)
                    {
                        resultat = "B3 : LA et MDE nécessaires.";
                    }
                    else if (la <= 45 && mde <= 45)
                    {
                        resultat = "B31";
                    }
                    else if (la > 45 && mde > 45)
                    {
                        resultat = "B32";
                    }
                    else
                    {
                        resultat = "B3 : résultats LA/MDE mixtes.";
                    }
                }

                // Niveau 3 : B4

                else if (sousClasse == "B4")
                {
                    if (ipiValide)
                    {
                        if (ipi <= 7) etat = "th";
                        else if (ipi <= 15) etat = "h";
                    }

                    if (etat == "" && eauValide)
                    {
                        if (rapport >= 1.25) etat = "th";
                        else if (rapport >= 1.10) etat = "h";
                        else if (rapport >= 0.90) etat = "m";
                        else if (rapport >= 0.60) etat = "s";
                        else etat = "ts";
                    }

                    if (etat == "")
                    {
                        resultat = "B4 : données hydriques insuffisantes.";
                    }
                    else if (!laValide || !mdeValide)
                    {
                        resultat = "B4" + etat + " : LA et MDE nécessaires.";
                    }
                    else if (la <= 45 && mde <= 45)
                    {
                        resultat = "B41" + etat;
                    }
                    else if (la > 45 && mde > 45)
                    {
                        resultat = "B42" + etat;
                    }
                    else
                    {
                        resultat = "B4 : résultats LA/MDE mixtes.";
                    }
                }

                // Niveau 3 : B5

                else if (sousClasse == "B5")
                {
                    if (ipiValide)
                    {
                        if (ipi <= 5) etat = "th";
                        else if (ipi <= 12) etat = "h";
                    }

                    if (etat == "" && eauValide)
                    {
                        if (rapport >= 1.25) etat = "th";
                        else if (rapport >= 1.10) etat = "h";
                        else if (rapport >= 0.90) etat = "m";
                        else if (rapport >= 0.60) etat = "s";
                        else etat = "ts";
                    }

                    if (etat == "")
                    {
                        resultat = "B5 : données hydriques insuffisantes.";
                    }
                    else if (!laValide || !mdeValide)
                    {
                        resultat = "B5" + etat + " : LA et MDE nécessaires.";
                    }
                    else if (la <= 45 && mde <= 45)
                    {
                        resultat = "B51" + etat;
                    }
                    else if (la > 45 && mde > 45)
                    {
                        resultat = "B52" + etat;
                    }
                    else
                    {
                        resultat = "B5 : résultats LA/MDE mixtes.";
                    }
                }

                // Niveau 3 : B6

                else if (sousClasse == "B6")
                {
                    if (ipiValide)
                    {
                        if (ipi <= 4) etat = "th";
                        else if (ipi <= 10) etat = "h";
                        else if (ipi <= 25) etat = "m";
                    }

                    if (etat == "" && icValide)
                    {
                        if (ic <= 0.8) etat = "th";
                        else if (ic <= 1.0) etat = "h";
                        else if (ic <= 1.2) etat = "m";
                        else if (ic <= 1.3) etat = "s";
                        else etat = "ts";
                    }

                    if (etat == "" && eauValide)
                    {
                        if (rapport >= 1.30) etat = "th";
                        else if (rapport >= 1.10) etat = "h";
                        else if (rapport >= 0.90) etat = "m";
                        else if (rapport >= 0.70) etat = "s";
                        else etat = "ts";
                    }

                    if (etat == "")
                        resultat = "B6 : données hydriques insuffisantes.";
                    else
                        resultat = "B6" + etat;
                }

                if (sousClasse == "" && resultat == "")
                {
                    resultat = "Classe B : données insuffisantes.";
                }
            }

            // =========================
            // 5. CLASSE C - NIVEAU 2
            // =========================

            else if (dmax > 50)
            {
                if (p80 > 12)
                {
                    resultat = "C";
                }
                else if (vbsValide && vbs > 0.1)
                {
                    resultat = "C";
                }
                else
                {
                    resultat = "Données insuffisantes pour C.";
                }
            }

            // =========================
            // 6. RESULTAT FINAL
            // =========================

            else
            {
                resultat = "Classification impossible avec les données fournies.";
            }

            txtResultat.Text =
                "CLASSIFICATION GTR 92\n\n" +
                "Résultat : " + resultat;
        }
    }
}
