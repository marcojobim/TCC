import argparse
import json
import random
from datetime import datetime, timedelta


def generate_payload(target_mb: float, output_path: str, seed: int = 42) -> None:
    random.seed(seed)
    target_bytes = int(target_mb * 1024 * 1024)
    base_time = datetime(2026, 2, 28, 20, 17, 19, 253045)
    statuses = ["Normal", "Normal", "Normal", "Warning", "Critical"]

    record_count = 0

    with open(output_path, "w", encoding="utf-8") as f:
        f.write("[")

        while f.tell() < target_bytes:
            if record_count > 0:
                f.write(", ")

            record = {
                "Timestamp": (base_time + timedelta(seconds=record_count)).isoformat(),
                "Value": round(random.uniform(18.0, 95.0), 2),
                "Status": random.choice(statuses),
            }
            f.write(json.dumps(record, separators=(", ", ": ")))
            record_count += 1

        f.write("]")
        final_bytes = f.tell()

    print(
        f"Arquivo: {output_path} | "
        f"Tamanho: {final_bytes:,} bytes ({final_bytes / (1024 * 1024):.2f} MB) | "
        f"Registros: {record_count:,}"
    )


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Gerador determinístico de payloads JSON.")
    parser.add_argument("size_mb", type=float, help="Tamanho alvo aproximado em Megabytes (ex: 1 ou 40)")
    parser.add_argument("-o", "--output", type=str, default=None, help="Caminho do arquivo de saída")
    parser.add_argument("--seed", type=int, default=42, help="Semente do gerador pseudoaleatório")
    args = parser.parse_args()

    out_file = args.output or f"payload_{int(args.size_mb)}mb.json"
    generate_payload(args.size_mb, out_file, args.seed)