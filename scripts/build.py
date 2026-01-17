import subprocess
import os
import shutil

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
CLI_PROJECT = os.path.join(SCRIPT_DIR, "..", "CruzCli", "CruzCli.csproj")
OUT_DIR = os.path.join(SCRIPT_DIR, "..", "out")

def main():
    if os.path.exists(OUT_DIR):
        shutil.rmtree(OUT_DIR)
    os.makedirs(OUT_DIR, exist_ok=True)

    publish_cmd = [
        "dotnet", "publish", CLI_PROJECT,
        "-c", "Release",
        "-r", "win-x64",
        "--self-contained", "true",
        "/p:PublishSingleFile=true",
        "/p:PublishTrimmed=true",
        "/p:DebugType=None",
        "/p:DebugSymbols=false",
        "-o", OUT_DIR
    ]

    print("Publishing CruzCli...")
    subprocess.check_call(publish_cmd)
    print(f"CruzCli published to: {OUT_DIR}")

if __name__ == "__main__":
    main()
