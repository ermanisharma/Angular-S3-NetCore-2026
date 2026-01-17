docker build -t angular2026 .
docker buildx build --platform linux/amd64,linux/arm64 -t angular2026:latest --load .
docker buildx build --platform linux/amd64,linux/arm64 -t youruser/angular2026:latest --push .
docker run --rm -p 4200:80 angular2026
docker run -d --name angular2026_app -p 4200:80 angular2026
docker logs -f angular2026_app
docker exec -it angular2026_app /bin/sh
docker run --rm -p 4200:80 -v ${PWD}/dist/Angular2026/browser:/usr/share/nginx/html:ro nginx:alpine
To build :

```powershell
docker build -t angular2026 .
```

To run image to container :

```powershell
docker run -d -p 8080:80 --name angular-container angular2026
```
