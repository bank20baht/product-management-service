# Product Management Service

Simple ERP to show Angular + .NET Fullstack Project templete

# User for Testing RBAC in login page

```
admin / password อะไรก็ได้ → role Admin (view, sell, add product)
user / password อะไรก็ได้ → role User (view, add product)
dealer / password อะไรก็ได้ → role Dealer (view)
username อื่นๆ → not access
```

# Hosting

api (swagger)
https://product-management-api.20baht.com/swagger/index.html
web 
https://product-management-web.20baht.com/

deploy by argocd + k3s + port forward with cloudflare
gitops repo: https://github.com/bank20baht/product-management-service-gitops

## installation

```
git clone git@github.com:bank20baht/product-management-service.git
cd product-management-service
docker-compose up
```

and using init.sql at root to init database.

## Tect Stack

- Angular 20 standalone
- .NET 8 minimal api
- MS Sql Server 2019
- Server Sent Event for refetch stock list look like realtime
- i18n for en-th website
- docker/podman
- promethus metrics in dotnet
- Server Sent Event
- github action for ci
- docker hub to push frontend/backend images
- argocd for cd
- k3s
- cloudflare tunnel

## System Architechture

<img width="1441" height="682" alt="image" src="https://github.com/user-attachments/assets/6db8840e-dd61-420a-985c-e5d54418a7a8" />


## api docs

if you run docker-compose go to http://localhost:4000/swagger/index.html

## using cicd with github action + argocd
<img width="1133" height="506" alt="Screenshot 2569-01-26 at 02 23 10" src="https://github.com/user-attachments/assets/775b1006-2350-4171-9cb1-95f84c93c0d5" />
<img width="1091" height="666" alt="Screenshot 2569-01-26 at 02 23 57" src="https://github.com/user-attachments/assets/97621197-a714-42ba-9405-4a4d6add11a0" />





