"""Render the original Razor views and copy their assets for GitHub Pages."""

import argparse
import os
import shutil
import socket
import subprocess
import tempfile
import time
from pathlib import Path
from urllib.error import URLError
from urllib.request import urlopen

PROJECT = Path(__file__).resolve().parents[1] / "OIT" / "OIT.csproj"
ROUTES = ("", "Home/People", "Home/Degrees", "Home/Minors",
          "Home/Employment", "Home/Courses", "Home/dynTest")


def read_url(url):
    with urlopen(url, timeout=45) as response:
        return response.read()


def export(output, base_path):
    with tempfile.TemporaryDirectory(prefix="oit-render-") as temporary:
        published = Path(temporary) / "app"
        subprocess.run(
            ["dotnet", "publish", str(PROJECT), "-c", "Release", "-o", str(published), "--nologo"],
            check=True,
        )
        with socket.socket() as socket_for_port:
            socket_for_port.bind(("127.0.0.1", 0))
            port = socket_for_port.getsockname()[1]
        addr = f"http://127.0.0.1:{port}"
        base_url = f"{addr}{base_path}/"
        env = {**os.environ, "ASPNETCORE_ENVIRONMENT": "StaticExport"}
        args = ["dotnet", str(published / "OIT.dll"), f"--urls={addr}", f"--PathBase={base_path}"]
        log_path = Path(temporary) / "server.log"
        with log_path.open("w+", encoding="utf-8") as log:
            server = subprocess.Popen(args, cwd=published, env=env, stdout=log, stderr=log)
            try:
                for attempt in range(80):
                    if server.poll() is not None:
                        raise RuntimeError("The render server exited during startup")
                    try:
                        read_url(base_url + "favicon.ico")
                    except URLError:
                        time.sleep(0.25)
                    else:
                        break
                else:
                    raise RuntimeError("The render server did not start")
                with tempfile.TemporaryDirectory(prefix="oit-static-") as staging:
                    stage = Path(staging) / "site"
                    shutil.copytree(published / "wwwroot", stage)
                    for route in ROUTES:
                        content = read_url(base_url + route)
                        page = stage / route / "index.html"
                        page.parent.mkdir(parents=True, exist_ok=True)
                        page.write_bytes(content)
                        print("Rendered", "/" + route)
                    (stage / ".nojekyll").touch()
                    shutil.copytree(stage, output, dirs_exist_ok=True)
            except Exception:
                log.seek(0)
                print(log.read())
                raise
            finally:
                server.terminate()
                server.wait(timeout=10)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--base-path", default="")
    options = parser.parse_args()
    export(options.output.resolve(), options.base_path.rstrip("/"))
