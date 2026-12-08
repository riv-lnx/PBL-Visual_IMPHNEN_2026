import json
import sys

import numpy as np
import skfuzzy as fuzz
from skfuzzy import control as ctrl


KATEGORI_INPUT = ["Sangat Kecil", "Kecil", "Sedang", "Besar", "Sangat Besar"]
KATEGORI_OUTPUT = ["Sangat Kurang", "Kurang", "Cukup", "Baik", "Sangat Baik"]
TITIK_MF = [
    [20, 20, 40],
    [20, 40, 60],
    [40, 60, 80],
    [60, 80, 100],
    [80, 100, 100],
]


def buat_himpunan(variabel, kategori):
    for nama, titik in zip(kategori, TITIK_MF):
        variabel[nama] = fuzz.trimf(variabel.universe, titik)


def kategori_angka(a, b):
    # Hasil = pembulatan (a + b) / 2, dengan 0.5 dibulatkan ke atas.
    return int(np.floor(((a + b) / 2.0) + 0.5))


def build_hierarchical_rules():
    universe = np.arange(20, 101, 1)

    ped = ctrl.Antecedent(universe, "Pedagogik")
    pro = ctrl.Antecedent(universe, "Profesional")
    kep = ctrl.Antecedent(universe, "Kepribadian")
    sos = ctrl.Antecedent(universe, "Sosial")
    akademik = ctrl.Consequent(universe, "Akademik")
    karakter = ctrl.Consequent(universe, "Karakter")

    akademik_in = ctrl.Antecedent(universe, "Akademik")
    karakter_in = ctrl.Antecedent(universe, "Karakter")
    nilai_edom = ctrl.Consequent(universe, "Nilai EDOM")

    for variabel in [ped, pro, kep, sos, akademik, karakter,
                     akademik_in, karakter_in]:
        buat_himpunan(variabel, KATEGORI_INPUT)
    buat_himpunan(nilai_edom, KATEGORI_OUTPUT)

    rules_akademik = []
    rules_karakter = []
    rules_edom = []

    for target in range(5):
        combos_akademik = []
        combos_karakter = []
        combos_edom = []
        for a in range(5):
            for b in range(5):
                if kategori_angka(a, b) == target:
                    combos_akademik.append(
                        ped[KATEGORI_INPUT[a]] & pro[KATEGORI_INPUT[b]]
                    )
                    combos_karakter.append(
                        kep[KATEGORI_INPUT[a]] & sos[KATEGORI_INPUT[b]]
                    )
                    combos_edom.append(
                        akademik_in[KATEGORI_INPUT[a]]
                        & karakter_in[KATEGORI_INPUT[b]]
                    )

        antecedent = combos_akademik[0]
        for combo in combos_akademik[1:]:
            antecedent = antecedent | combo
        rules_akademik.append(ctrl.Rule(antecedent, akademik[KATEGORI_INPUT[target]]))

        antecedent = combos_karakter[0]
        for combo in combos_karakter[1:]:
            antecedent = antecedent | combo
        rules_karakter.append(ctrl.Rule(antecedent, karakter[KATEGORI_INPUT[target]]))

        antecedent = combos_edom[0]
        for combo in combos_edom[1:]:
            antecedent = antecedent | combo
        rules_edom.append(
            ctrl.Rule(antecedent, nilai_edom[KATEGORI_OUTPUT[target]])
        )

    akademik_system = ctrl.ControlSystemSimulation(
        ctrl.ControlSystem(rules_akademik)
    )
    karakter_system = ctrl.ControlSystemSimulation(
        ctrl.ControlSystem(rules_karakter)
    )
    edom_system = ctrl.ControlSystemSimulation(
        ctrl.ControlSystem(rules_edom)
    )

    return (ped, pro, kep, sos, akademik, karakter, akademik_in,
            karakter_in, nilai_edom, akademik_system, karakter_system,
            edom_system)


(ped, pro, kep, sos, akademik, karakter, akademik_in,
 karakter_in, nilai_edom, akademik_system,
 karakter_system, edom_system) = build_hierarchical_rules()


def clamp_20_100(val):
    angka = float(str(val).strip().replace(",", "."))
    if angka <= 5.0:
        angka = angka * 20.0
    return max(20.0, min(100.0, angka))


def kategori_dari_edom(nilai):
    membership = {}
    for nama in KATEGORI_OUTPUT:
        membership[nama] = round(
            float(fuzz.interp_membership(
                nilai_edom.universe,
                nilai_edom[nama].mf,
                nilai,
            )),
            4,
        )
    kategori = max(membership, key=membership.get)
    return kategori, membership


def kategori_dari_mf_input(variabel, nilai):
    membership = {}
    for nama in KATEGORI_INPUT:
        membership[nama] = float(
            fuzz.interp_membership(variabel.universe, variabel[nama].mf, nilai)
        )
    kategori_input = max(membership, key=membership.get)
    kategori_index = KATEGORI_INPUT.index(kategori_input)
    return KATEGORI_OUTPUT[kategori_index]


def hitung_fuzzy(rata_ped, rata_pro, rata_kep, rata_sos):
    p = clamp_20_100(rata_ped)
    pr = clamp_20_100(rata_pro)
    k = clamp_20_100(rata_kep)
    s = clamp_20_100(rata_sos)

    akademik_system.input["Pedagogik"] = p
    akademik_system.input["Profesional"] = pr
    akademik_system.compute()
    akademik_value = float(akademik_system.output["Akademik"])

    karakter_system.input["Kepribadian"] = k
    karakter_system.input["Sosial"] = s
    karakter_system.compute()
    karakter_value = float(karakter_system.output["Karakter"])

    edom_system.input["Akademik"] = akademik_value
    edom_system.input["Karakter"] = karakter_value
    edom_system.compute()
    edom_value = float(edom_system.output["Nilai EDOM"])

    kategori, membership = kategori_dari_edom(edom_value)

    return {
        "pedagogik": round(p, 2),
        "kategori_pedagogik": kategori_dari_mf_input(ped, p),
        "profesional": round(pr, 2),
        "kategori_profesional": kategori_dari_mf_input(pro, pr),
        "kepribadian": round(k, 2),
        "kategori_kepribadian": kategori_dari_mf_input(kep, k),
        "sosial": round(s, 2),
        "kategori_sosial": kategori_dari_mf_input(sos, s),
        "akademik": round(akademik_value, 2),
        "karakter": round(karakter_value, 2),
        "nilai_edom": round(edom_value, 2),
        "kategori": kategori,
        "membership": membership,
    }


def parse_angka(teks):
    return float(str(teks).strip().replace(",", "."))


if __name__ == "__main__":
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
    else:
        sys.stderr.write(
            "Penggunaan:\n"
            "  python FuzzyLengkap.py <rata_pedagogik> <rata_profesional> "
            "<rata_kepribadian> <rata_sosial>\n"
            "  python FuzzyLengkap.py --batch\n"
        )
        sys.exit(2)
