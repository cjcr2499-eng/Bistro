# Publicación segura en GitHub

1. Copiar estos archivos a la raíz de Bistro. Mantener la configuración local actual fuera del historial público: antes de `git add`, sustituir el servidor en `Bistro.Web/appsettings.json` por `localhost\\SQLEXPRESS` (dos barras en JSON) y guardar la conexión real mediante User Secrets según README. No incluir respaldos, credenciales, ni capturas con datos privados.
2. Crear un repositorio vacío privado llamado Bistro en GitHub (sin README inicial), y copiar su URL HTTPS. Revisar permisos y licencias de imágenes antes de hacerlo público.
3. Desde PowerShell en C:\Proyectos\Bistro:

```powershell
git --version
git status
```

Si todavía no existe repositorio local:

```powershell
git init -b main
git add .gitignore 01_BaseDatos.sql Bistro.slnx Bistro.Web
git status --short
git diff --cached --stat
git commit -m "feat: incorporar version funcional de Bistro"
git remote add origin https://github.com/TU-USUARIO/Bistro.git
git push -u origin main
git switch -c develop
git push -u origin develop
git switch -c docs/documentacion
git add README.md docs
git commit -m "docs: agregar instalacion, requerimientos y diagrama ER"
git push -u origin docs/documentacion
```

Si ya existe un repositorio local, revisar sus ramas y remotos antes de ejecutar init o remote add. No usar force push. Crear pull request docs/documentacion → develop, revisar y fusionar. Después preparar feature/ui-refinement desde develop actualizado; hacer commits reales de cambios estéticos y abrir PR hacia develop. Finalmente fusionar develop → main. Compartir acceso con el docente si el repositorio es privado. Registrar URL y capturas de ramas, commits y PR en el documento.
