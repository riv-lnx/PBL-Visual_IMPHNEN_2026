import json
import math
import sys

import numpy as np
import skfuzzy as fuzz
from skfuzzy import control as ctrl


INPUT_NAMES = ["Sangat Kecil", "Kecil", "Sedang", "Besar", "Sangat Besar"]
OUTPUT_NAMES = ["Sangat Kurang", "Kurang", "Cukup", "Baik", "Sangat Baik"]
MF_POINTS = [
    [20, 20, 40],
    [20, 40, 60],
    [40, 60, 80],
    [60, 80, 100],
    [80, 100, 100],
]
INPUT_KEYS = {
    "pedagogik": "Pedagogik",
    "profesional": "Profesional",
    "kepribadian": "Kepribadian",
    "sosial": "Sosial",
}

# Bobot = jumlah butir kuesioner (Pedagogik 9, Profesional 8, Kepribadian 6, Sosial 4)
# Sistem 1 (Akademik) : (9 x Pedagogik + 8 x Profesional) / 17
# Sistem 2 (Karakter) : (6 x Kepribadian + 4 x Sosial) / 10
# Sistem 3 (EDOM)     : (17 x Akademik + 10 x Karakter) / 27
WEIGHT_AKADEMIK = (9, 8)
WEIGHT_KARAKTER = (6, 4)
WEIGHT_EDOM = (17, 10)


def add_membership_functions(variable, names):
    for name, points in zip(names, MF_POINTS):
        variable[name] = fuzz.trimf(variable.universe, points)


def result_category(left, right, left_weight, right_weight):
    total = left_weight + right_weight
    return (2 * (left_weight * left + right_weight * right) + total) // (2 * total)


def create_rules(left, right, consequent, left_names, right_names, output_names, weights):
    rules = []
    for a in range(5):
        for b in range(5):
            target = result_category(a, b, *weights)
            antecedent = left[left_names[a]] & right[right_names[b]]
            rules.append(ctrl.Rule(antecedent, consequent[output_names[target]]))
    return rules


def new_system(rules):
    return ctrl.ControlSystemSimulation(ctrl.ControlSystem(rules))


universe = np.arange(20, 101, 1)
pedagogik = ctrl.Antecedent(universe, "Pedagogik")
profesional = ctrl.Antecedent(universe, "Profesional")
kepribadian = ctrl.Antecedent(universe, "Kepribadian")
sosial = ctrl.Antecedent(universe, "Sosial")
akademik = ctrl.Consequent(universe, "Akademik")
karakter = ctrl.Consequent(universe, "Karakter")
akademik_input = ctrl.Antecedent(universe, "Akademik")
karakter_input = ctrl.Antecedent(universe, "Karakter")
nilai_edom = ctrl.Consequent(universe, "Nilai EDOM")

for variable in [
    pedagogik, profesional, kepribadian, sosial,
    akademik, karakter, akademik_input, karakter_input,
]:
    add_membership_functions(variable, INPUT_NAMES)
add_membership_functions(nilai_edom, OUTPUT_NAMES)

akademik_system = new_system(create_rules(
    pedagogik, profesional, akademik, INPUT_NAMES, INPUT_NAMES, INPUT_NAMES,
    WEIGHT_AKADEMIK,
))
karakter_system = new_system(create_rules(
    kepribadian, sosial, karakter, INPUT_NAMES, INPUT_NAMES, INPUT_NAMES,
    WEIGHT_KARAKTER,
))
edom_system = new_system(create_rules(
    akademik_input, karakter_input, nilai_edom,
    INPUT_NAMES, INPUT_NAMES, OUTPUT_NAMES,
    WEIGHT_EDOM,
))


def parse_number(value):
    num = float(str(value).strip().replace(",", "."))
    if not math.isfinite(num):
        raise ValueError(f"Nilai input fuzzy tidak valid: {value}")
    return num


def clamp_input(value):
    return max(20.0, min(100.0, value))


def membership_values(variable, value, names):
    return {
        name: round(float(fuzz.interp_membership(
            variable.universe, variable[name].mf, value
        )), 6)
        for name in names
    }


def output_rule_activations(academic_value, character_value):
    academic_mu = membership_values(akademik_input, academic_value, INPUT_NAMES)
    character_mu = membership_values(karakter_input, character_value, INPUT_NAMES)
    activations = {name: 0.0 for name in OUTPUT_NAMES}
    for a in range(5):
        for b in range(5):
            output_index = result_category(a, b, *WEIGHT_EDOM)
            firing = min(
                academic_mu[INPUT_NAMES[a]],
                character_mu[INPUT_NAMES[b]],
            )
            target = OUTPUT_NAMES[output_index]
            activations[target] = max(activations[target], firing)
    return activations


def fuzzy_result(values):
    raw_inputs = {
        key: parse_number(value)
        for key, value in zip(INPUT_KEYS, values)
    }
    bounded = {key: clamp_input(value) for key, value in raw_inputs.items()}
    variables = {
        "pedagogik": pedagogik,
        "profesional": profesional,
        "kepribadian": kepribadian,
        "sosial": sosial,
    }
    memberships = {
        key: membership_values(variables[key], bounded[key], INPUT_NAMES)
        for key in INPUT_KEYS
    }

    akademik_system.input["Pedagogik"] = bounded["pedagogik"]
    akademik_system.input["Profesional"] = bounded["profesional"]
    akademik_system.compute()
    academic_value = float(akademik_system.output["Akademik"])

    karakter_system.input["Kepribadian"] = bounded["kepribadian"]
    karakter_system.input["Sosial"] = bounded["sosial"]
    karakter_system.compute()
    character_value = float(karakter_system.output["Karakter"])

    edom_system.input["Akademik"] = academic_value
    edom_system.input["Karakter"] = character_value
    edom_system.compute()
    score = float(edom_system.output["Nilai EDOM"])

    output_memberships = membership_values(nilai_edom, score, OUTPUT_NAMES)
    category = max(output_memberships, key=output_memberships.get)
    activations = output_rule_activations(academic_value, character_value)

    return {
        "input": raw_inputs,
        "derajat_input": memberships,
        "output": {
            "nilai_fuzzy": round(score, 2),
            "kategori": category,
            "aktivasi": activations,
        },
    }


def process_item(item):
    return fuzzy_result([
        item["ped"], item["pro"], item["kep"], item["sos"]
    ])


if __name__ == "__main__":
    try:
        if len(sys.argv) == 2 and sys.argv[1] == "--batch":
            payload_text = sys.stdin.buffer.read().decode("utf-8-sig")
            payload = json.loads(payload_text or "[]")
            print(json.dumps([process_item(item) for item in payload], ensure_ascii=False, allow_nan=False))
        elif len(sys.argv) == 5:
            print(json.dumps(fuzzy_result(sys.argv[1:]), ensure_ascii=False, allow_nan=False))
        else:
            sys.stderr.write(
                "Penggunaan: python FuzzyLengkap.py <ped> <pro> <kep> <sos> "
                "atau python FuzzyLengkap.py --batch\n"
            )
            sys.exit(2)
    except Exception as exc:
        sys.stderr.write(f"Fuzzy Error: {exc}\n")
        sys.exit(1)