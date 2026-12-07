import json
import sys
import numpy as np
import skfuzzy as fuzz
from skfuzzy import control as ctrl

# Fuzzy variables
# DIKOREKSI: np.linspace agar titik terakhir tepat 5 (np.arange 1..5.01 berakhir di 5.0000000000000036)
rata_pedagogik = ctrl.Antecedent(np.linspace(1, 5, 401), "Rata-rata Pedagogik")
rata_profesional = ctrl.Antecedent(np.linspace(1, 5, 401), "Rata-rata Profesional")
rata_kepribadian = ctrl.Antecedent(np.linspace(1, 5, 401), "Rata-rata Kepribadian")
rata_sosial = ctrl.Antecedent(np.linspace(1, 5, 401), "Rata-rata Sosial")

pedagogik = ctrl.Consequent(np.arange(0, 101, 1), "Kompetensi Pedagogik")
profesional = ctrl.Consequent(np.arange(0, 101, 1), "Kompetensi Profesional")
kepribadian = ctrl.Consequent(np.arange(0, 101, 1), "Kompetensi Kepribadian")
sosial = ctrl.Consequent(np.arange(0, 101, 1), "Kompetensi Sosial")
nilai_akhir = ctrl.Consequent(np.arange(0, 101, 1), "Nilai Akhir EDOM")

# Membership functions
rata_pedagogik["Sangat Kurang"] = fuzz.trimf(rata_pedagogik.universe, [1, 1, 2])
rata_pedagogik["Kurang"] = fuzz.trimf(rata_pedagogik.universe, [1, 2, 3])
rata_pedagogik["Cukup"] = fuzz.trimf(rata_pedagogik.universe, [2, 3, 4])
rata_pedagogik["Baik"] = fuzz.trimf(rata_pedagogik.universe, [3, 4, 5])
rata_pedagogik["Sangat Baik"] = fuzz.trimf(rata_pedagogik.universe, [4, 5, 5])

rata_profesional["Sangat Kurang"] = fuzz.trimf(rata_profesional.universe, [1, 1, 2])
rata_profesional["Kurang"] = fuzz.trimf(rata_profesional.universe, [1, 2, 3])
rata_profesional["Cukup"] = fuzz.trimf(rata_profesional.universe, [2, 3, 4])
rata_profesional["Baik"] = fuzz.trimf(rata_profesional.universe, [3, 4, 5])
rata_profesional["Sangat Baik"] = fuzz.trimf(rata_profesional.universe, [4, 5, 5])





















rata_kepribadian["Sangat Kurang"] = fuzz.trimf(rata_kepribadian.universe, [1, 1, 2])
rata_kepribadian["Kurang"] = fuzz.trimf(rata_kepribadian.universe, [1, 2, 3])
rata_kepribadian["Cukup"] = fuzz.trimf(rata_kepribadian.universe, [2, 3, 4])
rata_kepribadian["Baik"] = fuzz.trimf(rata_kepribadian.universe, [3, 4, 5])
rata_kepribadian["Sangat Baik"] = fuzz.trimf(rata_kepribadian.universe, [4, 5, 5])

rata_sosial["Sangat Kurang"] = fuzz.trimf(rata_sosial.universe, [1, 1, 2])
rata_sosial["Kurang"] = fuzz.trimf(rata_sosial.universe, [1, 2, 3])
rata_sosial["Cukup"] = fuzz.trimf(rata_sosial.universe, [2, 3, 4])
rata_sosial["Baik"] = fuzz.trimf(rata_sosial.universe, [3, 4, 5])
rata_sosial["Sangat Baik"] = fuzz.trimf(rata_sosial.universe, [4, 5, 5])

pedagogik["Sangat Kurang"] = fuzz.trimf(pedagogik.universe, [20, 20, 40])
pedagogik["Kurang"] = fuzz.trimf(pedagogik.universe, [20, 40, 60])
pedagogik["Cukup"] = fuzz.trimf(pedagogik.universe, [40, 60, 80])
pedagogik["Baik"] = fuzz.trimf(pedagogik.universe, [60, 80, 100])
pedagogik["Sangat Baik"] = fuzz.trimf(pedagogik.universe, [80, 100, 100])

profesional["Sangat Kurang"] = fuzz.trimf(profesional.universe, [20, 20, 40])
profesional["Kurang"] = fuzz.trimf(profesional.universe, [20, 40, 60])
profesional["Cukup"] = fuzz.trimf(profesional.universe, [40, 60, 80])
profesional["Baik"] = fuzz.trimf(profesional.universe, [60, 80, 100])
profesional["Sangat Baik"] = fuzz.trimf(profesional.universe, [80, 100, 100])

kepribadian["Sangat Kurang"] = fuzz.trimf(kepribadian.universe, [20, 20, 40])
kepribadian["Kurang"] = fuzz.trimf(kepribadian.universe, [20, 40, 60])
kepribadian["Cukup"] = fuzz.trimf(kepribadian.universe, [40, 60, 80])
kepribadian["Baik"] = fuzz.trimf(kepribadian.universe, [60, 80, 100])
kepribadian["Sangat Baik"] = fuzz.trimf(kepribadian.universe, [80, 100, 100])

sosial["Sangat Kurang"] = fuzz.trimf(sosial.universe, [20, 20, 40])
sosial["Kurang"] = fuzz.trimf(sosial.universe, [20, 40, 60])
sosial["Cukup"] = fuzz.trimf(sosial.universe, [40, 60, 80])
sosial["Baik"] = fuzz.trimf(sosial.universe, [60, 80, 100])
sosial["Sangat Baik"] = fuzz.trimf(sosial.universe, [80, 100, 100])

nilai_akhir["Sangat Kurang"] = fuzz.trimf(nilai_akhir.universe, [20, 20, 40])
nilai_akhir["Kurang"] = fuzz.trimf(nilai_akhir.universe, [20, 40, 60])
nilai_akhir["Cukup"] = fuzz.trimf(nilai_akhir.universe, [40, 60, 80])
nilai_akhir["Baik"] = fuzz.trimf(nilai_akhir.universe, [60, 80, 100])
nilai_akhir["Sangat Baik"] = fuzz.trimf(nilai_akhir.universe, [80, 100, 100])

# Rule-based system (per kompetensi)
rule_ped1 = ctrl.Rule(antecedent=(rata_pedagogik["Sangat Kurang"]), consequent=pedagogik["Sangat Kurang"])
rule_ped2 = ctrl.Rule(antecedent=(rata_pedagogik["Kurang"]), consequent=pedagogik["Kurang"])
rule_ped3 = ctrl.Rule(antecedent=(rata_pedagogik["Cukup"]), consequent=pedagogik["Cukup"])
rule_ped4 = ctrl.Rule(antecedent=(rata_pedagogik["Baik"]), consequent=pedagogik["Baik"])
rule_ped5 = ctrl.Rule(antecedent=(rata_pedagogik["Sangat Baik"]), consequent=pedagogik["Sangat Baik"])

rule_pro1 = ctrl.Rule(antecedent=(rata_profesional["Sangat Kurang"]), consequent=profesional["Sangat Kurang"])
rule_pro2 = ctrl.Rule(antecedent=(rata_profesional["Kurang"]), consequent=profesional["Kurang"])
rule_pro3 = ctrl.Rule(antecedent=(rata_profesional["Cukup"]), consequent=profesional["Cukup"])
rule_pro4 = ctrl.Rule(antecedent=(rata_profesional["Baik"]), consequent=profesional["Baik"])
rule_pro5 = ctrl.Rule(antecedent=(rata_profesional["Sangat Baik"]), consequent=profesional["Sangat Baik"])

rule_kep1 = ctrl.Rule(antecedent=(rata_kepribadian["Sangat Kurang"]), consequent=kepribadian["Sangat Kurang"])
rule_kep2 = ctrl.Rule(antecedent=(rata_kepribadian["Kurang"]), consequent=kepribadian["Kurang"])
rule_kep3 = ctrl.Rule(antecedent=(rata_kepribadian["Cukup"]), consequent=kepribadian["Cukup"])
rule_kep4 = ctrl.Rule(antecedent=(rata_kepribadian["Baik"]), consequent=kepribadian["Baik"])
rule_kep5 = ctrl.Rule(antecedent=(rata_kepribadian["Sangat Baik"]), consequent=kepribadian["Sangat Baik"])

rule_sos1 = ctrl.Rule(antecedent=(rata_sosial["Sangat Kurang"]), consequent=sosial["Sangat Kurang"])
rule_sos2 = ctrl.Rule(antecedent=(rata_sosial["Kurang"]), consequent=sosial["Kurang"])
rule_sos3 = ctrl.Rule(antecedent=(rata_sosial["Cukup"]), consequent=sosial["Cukup"])
rule_sos4 = ctrl.Rule(antecedent=(rata_sosial["Baik"]), consequent=sosial["Baik"])
rule_sos5 = ctrl.Rule(antecedent=(rata_sosial["Sangat Baik"]), consequent=sosial["Sangat Baik"])

# ======================================================================
# RULE-BASED SYSTEM: NILAI AKHIR EDOM (gabungan 4 kompetensi)
# ======================================================================
# Nama singkat agar satu baris aturan tidak terlalu panjang.
# Ini bukan variabel baru, hanya nama lain untuk variabel yang sama.
ped = rata_pedagogik
pro = rata_profesional
kep = rata_kepribadian
sos = rata_sosial

# CARA MEMBACA ATURAN
# Satu baris aturan berarti:
#   (ped = A DAN pro = B DAN kep = C DAN sos = D)
# Tanda "|" berarti ATAU. Jadi satu aturan berisi banyak kombinasi, dan jika
# salah satu kombinasi terpenuhi, nilai akhir EDOM mengikuti kategori aturan itu.
#
# Ada 5 x 5 x 5 x 5 = 625 kombinasi kategori rata-rata (Pedagogik, Profesional,
# Kepribadian, Sosial). Setiap kombinasi dimasukkan ke SATU dari 5 aturan
# menurut skor berbobot berikut:
#
#   nomor kategori: Sangat Kurang = 0, Kurang = 1, Cukup = 2, Baik = 3, Sangat Baik = 4
#
#   skor = (nomor_ped x 9 + nomor_pro x 8 + nomor_kep x 6 + nomor_sos x 4) / 27
#
#   bobot 9, 8, 6, 4 = jumlah pertanyaan tiap kompetensi
#   27 = jumlah seluruh pertanyaan
#   skor dibulatkan ke bilangan bulat terdekat (0,5 ke atas dibulatkan naik)
#   hasil pembulatan = nomor kategori nilai akhir EDOM
#
# Contoh: (Baik, Baik, Cukup, Sangat Baik) = nomor 3, 3, 2, 4
#   skor = (3x9 + 3x8 + 2x6 + 4x4) / 27 = (27 + 24 + 12 + 16) / 27 = 79 / 27 = 2,93
#   dibulatkan 3 -> kategori Baik -> kombinasi ini ada di Rule 4
#
# Jumlah kombinasi tiap aturan:
#   Rule 1 (Sangat Kurang) = 11   Rule 2 (Kurang) = 151   Rule 3 (Cukup) = 301
#   Rule 4 (Baik)          = 151  Rule 5 (Sangat Baik) = 11   Total = 625

# --------------------------------------------------------------------
# Rule 1: skor dibulatkan 0 -> nilai akhir EDOM = Sangat Kurang (11 kombinasi)
# --------------------------------------------------------------------
rule1 = ctrl.Rule(
    antecedent=(
        # --- Pedagogik = Sangat Kurang ---
        (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Kurang"])
        # --- Pedagogik = Kurang ---
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Kurang"])
    ),
    consequent=nilai_akhir["Sangat Kurang"],
)

# --------------------------------------------------------------------
# Rule 2: skor dibulatkan 1 -> nilai akhir EDOM = Kurang (151 kombinasi)
# --------------------------------------------------------------------
rule2 = ctrl.Rule(
    antecedent=(
        # --- Pedagogik = Sangat Kurang ---
        (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Kurang"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Cukup"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Baik"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Baik"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Baik"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Kurang"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Cukup"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Baik"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Sangat Kurang"])
        # --- Pedagogik = Kurang ---
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Baik"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Baik"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Baik"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Kurang"] & sos["Baik"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Baik"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Baik"] & kep["Kurang"] & sos["Sangat Kurang"])
        # --- Pedagogik = Cukup ---
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Baik"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Kurang"] & sos["Sangat Kurang"])
        # --- Pedagogik = Baik ---
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Kurang"])
        # --- Pedagogik = Sangat Baik ---
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Kurang"])
    ),
    consequent=nilai_akhir["Kurang"],
)

# --------------------------------------------------------------------
# Rule 3: skor dibulatkan 2 -> nilai akhir EDOM = Cukup (301 kombinasi)
# --------------------------------------------------------------------
rule3 = ctrl.Rule(
    antecedent=(
        # --- Pedagogik = Sangat Kurang ---
        (ped["Sangat Kurang"] & pro["Kurang"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Baik"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Baik"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Kurang"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Cukup"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Baik"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Baik"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Baik"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Baik"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Baik"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Baik"] & sos["Cukup"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Baik"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Cukup"])
        # --- Pedagogik = Kurang ---
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Kurang"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Cukup"] & sos["Baik"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Baik"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Baik"] & sos["Baik"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Kurang"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Kurang"] & sos["Baik"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Cukup"] & sos["Baik"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Baik"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Baik"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Baik"] & sos["Baik"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Kurang"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Kurang"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Baik"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Baik"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Baik"] & kep["Kurang"] & sos["Baik"])
        | (ped["Kurang"] & pro["Baik"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Baik"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Baik"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Baik"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Baik"] & kep["Cukup"] & sos["Baik"])
        | (ped["Kurang"] & pro["Baik"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Baik"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Baik"] & kep["Baik"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Baik"] & kep["Baik"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Baik"] & kep["Baik"] & sos["Baik"])
        | (ped["Kurang"] & pro["Baik"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Baik"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Baik"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Baik"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Baik"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Baik"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Baik"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Baik"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        # --- Pedagogik = Cukup ---
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Baik"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Baik"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Cukup"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Kurang"] & sos["Baik"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Cukup"] & sos["Baik"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Baik"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Baik"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Baik"] & sos["Baik"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Cukup"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Kurang"] & sos["Baik"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Cukup"] & sos["Baik"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Baik"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Baik"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Baik"] & sos["Baik"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Cukup"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Baik"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Baik"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Baik"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Baik"] & kep["Kurang"] & sos["Baik"])
        | (ped["Cukup"] & pro["Baik"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Baik"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Baik"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Baik"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Baik"] & kep["Cukup"] & sos["Baik"])
        | (ped["Cukup"] & pro["Baik"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Baik"] & kep["Baik"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Baik"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Kurang"])
        # --- Pedagogik = Baik ---
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Baik"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Baik"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Kurang"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Cukup"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Baik"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Baik"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Baik"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Baik"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Kurang"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Kurang"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Baik"] & pro["Kurang"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Baik"] & pro["Kurang"] & kep["Kurang"] & sos["Baik"])
        | (ped["Baik"] & pro["Kurang"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Kurang"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Kurang"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Baik"] & pro["Kurang"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Baik"] & pro["Kurang"] & kep["Cukup"] & sos["Baik"])
        | (ped["Baik"] & pro["Kurang"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Kurang"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Kurang"] & kep["Baik"] & sos["Kurang"])
        | (ped["Baik"] & pro["Kurang"] & kep["Baik"] & sos["Cukup"])
        | (ped["Baik"] & pro["Kurang"] & kep["Baik"] & sos["Baik"])
        | (ped["Baik"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Baik"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Baik"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Baik"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Baik"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Baik"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Cukup"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Cukup"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Baik"] & pro["Cukup"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Baik"] & pro["Cukup"] & kep["Kurang"] & sos["Baik"])
        | (ped["Baik"] & pro["Cukup"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Cukup"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Cukup"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Baik"] & pro["Cukup"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Baik"] & pro["Cukup"] & kep["Cukup"] & sos["Baik"])
        | (ped["Baik"] & pro["Cukup"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Cukup"] & kep["Baik"] & sos["Kurang"])
        | (ped["Baik"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Baik"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Baik"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Baik"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Baik"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Baik"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Baik"] & pro["Baik"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Baik"] & pro["Baik"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Baik"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Sangat Kurang"])
        # --- Pedagogik = Sangat Baik ---
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Kurang"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Baik"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Kurang"] & sos["Sangat Kurang"])
    ),
    consequent=nilai_akhir["Cukup"],
)

# --------------------------------------------------------------------
# Rule 4: skor dibulatkan 3 -> nilai akhir EDOM = Baik (151 kombinasi)
# --------------------------------------------------------------------
rule4 = ctrl.Rule(
    antecedent=(
        # --- Pedagogik = Sangat Kurang ---
        (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Sangat Kurang"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        # --- Pedagogik = Kurang ---
        | (ped["Kurang"] & pro["Baik"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Kurang"] & pro["Baik"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Baik"] & sos["Baik"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Kurang"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        # --- Pedagogik = Cukup ---
        | (ped["Cukup"] & pro["Cukup"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Cukup"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Baik"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Baik"] & kep["Baik"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Baik"] & kep["Baik"] & sos["Baik"])
        | (ped["Cukup"] & pro["Baik"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Baik"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Baik"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Baik"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Cukup"] & pro["Baik"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Baik"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Baik"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Baik"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Baik"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Baik"] & sos["Baik"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Cukup"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        # --- Pedagogik = Baik ---
        | (ped["Baik"] & pro["Kurang"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Baik"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Cukup"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Cukup"] & kep["Baik"] & sos["Cukup"])
        | (ped["Baik"] & pro["Cukup"] & kep["Baik"] & sos["Baik"])
        | (ped["Baik"] & pro["Cukup"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Baik"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Baik"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Baik"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Baik"] & kep["Kurang"] & sos["Baik"])
        | (ped["Baik"] & pro["Baik"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Baik"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Baik"] & pro["Baik"] & kep["Cukup"] & sos["Baik"])
        | (ped["Baik"] & pro["Baik"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Baik"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Baik"] & kep["Baik"] & sos["Kurang"])
        | (ped["Baik"] & pro["Baik"] & kep["Baik"] & sos["Cukup"])
        | (ped["Baik"] & pro["Baik"] & kep["Baik"] & sos["Baik"])
        | (ped["Baik"] & pro["Baik"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Baik"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Baik"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Baik"] & pro["Baik"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Baik"] & pro["Baik"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Baik"] & pro["Baik"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Baik"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Baik"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Baik"] & sos["Kurang"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Baik"] & sos["Cukup"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Baik"] & sos["Baik"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Cukup"])
        # --- Pedagogik = Sangat Baik ---
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Kurang"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Cukup"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Baik"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Baik"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Kurang"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Kurang"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Cukup"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Baik"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Baik"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Baik"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Cukup"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Kurang"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Cukup"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Baik"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Baik"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Baik"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Sangat Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Kurang"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Baik"] & sos["Sangat Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Baik"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Baik"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Sangat Kurang"])
    ),
    consequent=nilai_akhir["Baik"],
)

# --------------------------------------------------------------------
# Rule 5: skor dibulatkan 4 -> nilai akhir EDOM = Sangat Baik (11 kombinasi)
# --------------------------------------------------------------------
rule5 = ctrl.Rule(
    antecedent=(
        # --- Pedagogik = Baik ---
        (ped["Baik"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Baik"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        # --- Pedagogik = Sangat Baik ---
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Baik"] & kep["Sangat Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Cukup"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Baik"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Baik"] & sos["Sangat Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Kurang"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Cukup"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Baik"])
        | (ped["Sangat Baik"] & pro["Sangat Baik"] & kep["Sangat Baik"] & sos["Sangat Baik"])
    ),
    consequent=nilai_akhir["Sangat Baik"],
)

pedagogik_ctrl = ctrl.ControlSystem([rule_ped1, rule_ped2, rule_ped3, rule_ped4, rule_ped5])
pedagogik_system = ctrl.ControlSystemSimulation(pedagogik_ctrl)

profesional_ctrl = ctrl.ControlSystem([rule_pro1, rule_pro2, rule_pro3, rule_pro4, rule_pro5])
profesional_system = ctrl.ControlSystemSimulation(profesional_ctrl)

kepribadian_ctrl = ctrl.ControlSystem([rule_kep1, rule_kep2, rule_kep3, rule_kep4, rule_kep5])
kepribadian_system = ctrl.ControlSystemSimulation(kepribadian_ctrl)

sosial_ctrl = ctrl.ControlSystem([rule_sos1, rule_sos2, rule_sos3, rule_sos4, rule_sos5])
sosial_system = ctrl.ControlSystemSimulation(sosial_ctrl)

edom_ctrl = ctrl.ControlSystem([rule1, rule2, rule3, rule4, rule5])
edom_system = ctrl.ControlSystemSimulation(edom_ctrl)


def clamp_skala(val):
    """Membatasi nilai input rata-rata ke rentang valid [1.0, 5.0]."""
    return max(1.0, min(5.0, float(val)))


def parse_angka(teks):
    """Parsing angka desimal yang mendukung pemisah titik maupun koma."""
    return float(str(teks).strip().replace(",", "."))


def _kategori_dari_mf(consequent, nilai):
    """Menentukan kategori derajat keanggotaan tertinggi menggunakan MF bawaan."""
    mem = {
        "Sangat Kurang": round(float(fuzz.interp_membership(consequent.universe, consequent["Sangat Kurang"].mf, nilai)), 4),
        "Kurang": round(float(fuzz.interp_membership(consequent.universe, consequent["Kurang"].mf, nilai)), 4),
        "Cukup": round(float(fuzz.interp_membership(consequent.universe, consequent["Cukup"].mf, nilai)), 4),
        "Baik": round(float(fuzz.interp_membership(consequent.universe, consequent["Baik"].mf, nilai)), 4),
        "Sangat Baik": round(float(fuzz.interp_membership(consequent.universe, consequent["Sangat Baik"].mf, nilai)), 4),
    }
    return max(mem, key=mem.get), mem


def hitung_fuzzy(rata_ped, rata_pro, rata_kep, rata_sos):
    """Menghitung skor fuzzy 4 kompetensi, nilai akhir EDOM, kategori, dan derajat keanggotaan."""
    p = clamp_skala(rata_ped)
    pr = clamp_skala(rata_pro)
    k = clamp_skala(rata_kep)
    s = clamp_skala(rata_sos)

    pedagogik_system.input["Rata-rata Pedagogik"] = p
    profesional_system.input["Rata-rata Profesional"] = pr
    kepribadian_system.input["Rata-rata Kepribadian"] = k
    sosial_system.input["Rata-rata Sosial"] = s

    edom_system.input["Rata-rata Pedagogik"] = p
    edom_system.input["Rata-rata Profesional"] = pr
    edom_system.input["Rata-rata Kepribadian"] = k
    edom_system.input["Rata-rata Sosial"] = s

    pedagogik_system.compute()
    profesional_system.compute()
    kepribadian_system.compute()
    sosial_system.compute()
    edom_system.compute()

    pedagogik_value = float(pedagogik_system.output["Kompetensi Pedagogik"])
    profesional_value = float(profesional_system.output["Kompetensi Profesional"])
    kepribadian_value = float(kepribadian_system.output["Kompetensi Kepribadian"])
    sosial_value = float(sosial_system.output["Kompetensi Sosial"])
    edom_value = float(edom_system.output["Nilai Akhir EDOM"])

    kat_ped, _ = _kategori_dari_mf(pedagogik, pedagogik_value)
    kat_pro, _ = _kategori_dari_mf(profesional, profesional_value)
    kat_kep, _ = _kategori_dari_mf(kepribadian, kepribadian_value)
    kat_sos, _ = _kategori_dari_mf(sosial, sosial_value)
    kategori, membership = _kategori_dari_mf(nilai_akhir, edom_value)

    return {
        "pedagogik": round(pedagogik_value, 2),
        "kategori_pedagogik": kat_ped,
        "profesional": round(profesional_value, 2),
        "kategori_profesional": kat_pro,
        "kepribadian": round(kepribadian_value, 2),
        "kategori_kepribadian": kat_kep,
        "sosial": round(sosial_value, 2),
        "kategori_sosial": kat_sos,
        "nilai_edom": round(edom_value, 2),
        "kategori": kategori,
        "membership": membership,
    }


def jalankan_mode_interaktif():
    def get_input(prompt, datatype, valid_range=None):
        while True:
            try:
                value = datatype(input(prompt))
                if valid_range is not None and (
                    value < valid_range[0] or value > valid_range[1]
                ):
                    raise ValueError()
                return value
            except ValueError:
                print("Input tidak valid. Silahkan coba lagi.")

    nama_dosen = input("Masukkan nama dosen: ")

    print("\nKompetensi Pedagogik (Skor 1 - 5)")
    p1 = get_input("1. Kesiapan kuliah (1 - 5): ", int, [1, 5])
    p2 = get_input("2. Keteraturan kuliah (1 - 5): ", int, [1, 5])
    p3 = get_input("3. Suasana kelas (1 - 5): ", int, [1, 5])
    p4 = get_input("4. Kejelasan materi (1 - 5): ", int, [1, 5])
    p5 = get_input("5. Media & teknologi (1 - 5): ", int, [1, 5])
    p6 = get_input("6. Variasi penilaian (1 - 5): ", int, [1, 5])
    p7 = get_input("7. Umpan balik (1 - 5): ", int, [1, 5])
    p8 = get_input("8. Kesesuaian ujian/tugas (1 - 5): ", int, [1, 5])
    p9 = get_input("9. Kesesuaian nilai (1 - 5): ", int, [1, 5])

    print("\nKompetensi Profesional (Skor 1 - 5)")
    p10 = get_input("10. Penjelasan sesuai GBPP/SAP (1 - 5): ", int, [1, 5])
    p11 = get_input("11. Contoh relevan (1 - 5): ", int, [1, 5])
    p12 = get_input("12. Keterkaitan antar topik (1 - 5): ", int, [1, 5])
    p13 = get_input("13. Keterkaitan dgn kehidupan (1 - 5): ", int, [1, 5])
    p14 = get_input("14. Isu mutakhir (1 - 5): ", int, [1, 5])
    p15 = get_input("15. Hasil penelitian (1 - 5): ", int, [1, 5])
    p16 = get_input("16. Pelibatan mhs dlm penelitian (1 - 5): ", int, [1, 5])
    p17 = get_input("17. Teknologi komunikasi (1 - 5): ", int, [1, 5])

    print("\nKompetensi Kepribadian (Skor 1 - 5)")
    p18 = get_input("18. Kewibawaan (1 - 5): ", int, [1, 5])
    p19 = get_input("19. Kearifan keputusan (1 - 5): ", int, [1, 5])
    p20 = get_input("20. Contoh sikap & perilaku (1 - 5): ", int, [1, 5])
    p21 = get_input("21. Satu kata dan tindakan (1 - 5): ", int, [1, 5])
    p22 = get_input("22. Pengendalian diri (1 - 5): ", int, [1, 5])
    p23 = get_input("23. Adil ke mahasiswa (1 - 5): ", int, [1, 5])

    print("\nKompetensi Sosial (Skor 1 - 5)")
    p24 = get_input("24. Menyampaikan pendapat (1 - 5): ", int, [1, 5])
    p25 = get_input("25. Menerima kritik & saran (1 - 5): ", int, [1, 5])
    p26 = get_input("26. Mengenal mahasiswa (1 - 5): ", int, [1, 5])
    p27 = get_input("27. Toleransi keberagaman (1 - 5): ", int, [1, 5])

    rata_ped = (p1 + p2 + p3 + p4 + p5 + p6 + p7 + p8 + p9) / 9.0
    rata_pro = (p10 + p11 + p12 + p13 + p14 + p15 + p16 + p17) / 8.0
    rata_kep = (p18 + p19 + p20 + p21 + p22 + p23) / 6.0
    rata_sos = (p24 + p25 + p26 + p27) / 4.0

    hasil = hitung_fuzzy(rata_ped, rata_pro, rata_kep, rata_sos)

    print(f"\nNilai Kompetensi Pedagogik   : {hasil['pedagogik']:.2f}")
    print(f"Nilai Kompetensi Profesional : {hasil['profesional']:.2f}")
    print(f"Nilai Kompetensi Kepribadian : {hasil['kepribadian']:.2f}")
    print(f"Nilai Kompetensi Sosial      : {hasil['sosial']:.2f}")
    print(f"Nilai Akhir EDOM             : {hasil['nilai_edom']:.2f}\n")
    for k_nama, v_deg in hasil["membership"].items():
        print(f"  {k_nama:15s}: {v_deg:.4f}")
    print(f"\nStatus EDOM untuk {nama_dosen}: {hasil['kategori']}")


if __name__ == "__main__":
    # Mode 1: Batch JSON via stdin -> python FuzzyLengkap.py --batch
    if len(sys.argv) == 2 and sys.argv[1] == "--batch":
        try:
            raw = sys.stdin.read().strip()
            items = json.loads(raw) if raw else []
            outputs = []
            for item in items:
                res = hitung_fuzzy(
                    parse_angka(item["ped"]),
                    parse_angka(item["pro"]),
                    parse_angka(item["kep"]),
                    parse_angka(item["sos"]),
                )
                res["id"] = item.get("id", 0)
                outputs.append(res)
            print(json.dumps(outputs, ensure_ascii=False))
        except Exception as exc:
            sys.stderr.write(f"Batch Fuzzy Error: {exc}\n")
            sys.exit(1)

    # Mode 2: Argumen langsung -> python FuzzyLengkap.py <ped> <pro> <kep> <sos>
    elif len(sys.argv) == 5:
        try:
            hasil = hitung_fuzzy(
                parse_angka(sys.argv[1]),
                parse_angka(sys.argv[2]),
                parse_angka(sys.argv[3]),
                parse_angka(sys.argv[4]),
            )
            print(json.dumps(hasil, ensure_ascii=False))
        except Exception as exc:
            sys.stderr.write(f"Fuzzy Error: {exc}\n")
            sys.exit(1)

    # Mode 3: Interaktif manual di terminal
    elif len(sys.argv) == 1:
        jalankan_mode_interaktif()

    else:
        sys.stderr.write(
            "Penggunaan:\n"
            "  python FuzzyLengkap.py <rata_pedagogik> <rata_profesional> <rata_kepribadian> <rata_sosial>\n"
            "  python FuzzyLengkap.py --batch\n"
        )
        sys.exit(2)