# Underwriting Workbench — local Kubernetes practice project

A small, interview-friendly application inspired by the service areas visible in your Visual Studio screenshots.

## Architecture

```text
Browser
  |
  v
React UI (Nginx container)
  |  /api/* reverse proxy
  v
ASP.NET Core Web API
  |
  v
PostgreSQL
```

Kubernetes resources:
- `frontend`: Deployment + ClusterIP Service
- `api`: Deployment + ClusterIP Service + readiness/liveness probes
- `postgres`: StatefulSet + Service + PersistentVolumeClaim
- `postgres-secret`: demo database credentials

## Prerequisites

- Docker
- Minikube
- kubectl
- .NET 8 SDK (optional, for running API outside Kubernetes)
- Node.js 20+ (optional, for running UI outside Kubernetes)

## 1. Start Minikube

```bash
minikube start --cpus=4 --memory=6144
kubectl get nodes
```

## 2. Build images inside Minikube

This avoids needing to push images to a registry.

```bash
minikube image build -t underwriting-api:1.0 ./backend
minikube image build -t underwriting-frontend:1.0 ./frontend
```

On Windows PowerShell, run the same commands in PowerShell. If your Minikube setup uses Docker Desktop's daemon instead, you can also use `docker build` and then `minikube image load <image-name>`.

## 3. Deploy PostgreSQL, API and frontend

```bash
kubectl apply -f k8s/00-postgres.yaml
kubectl rollout status statefulset/postgres
kubectl apply -f k8s/01-api.yaml
kubectl apply -f k8s/02-frontend.yaml
kubectl get pods
kubectl get svc
```

The API waits for PostgreSQL to become reachable and creates the demo schema on startup.

## 4. Open the application

```bash
minikube service frontend --url
```

Open the URL printed by Minikube. The UI calls `/api/applications`; Nginx forwards that path to the API Service inside the cluster.

If `minikube service` does not open a tunnel in your terminal, use:

```bash
kubectl port-forward service/frontend 8088:80
```

Then open http://localhost:8088.

## 5. Useful practice commands

```bash
kubectl get all
kubectl describe pod <pod-name>
kubectl logs deployment/api
kubectl logs statefulset/postgres
kubectl get pvc
kubectl scale deployment/api --replicas=2
kubectl rollout status deployment/api
kubectl rollout history deployment/api
kubectl delete -f k8s/02-frontend.yaml
kubectl apply -f k8s/02-frontend.yaml
```

To test self-healing, delete one API pod and watch Kubernetes recreate it:

```bash
kubectl get pods -w
kubectl delete pod <api-pod-name>
```

## 6. Test the API directly

```bash
kubectl port-forward service/api 8080:8080
```

In another terminal:

```bash
curl http://localhost:8080/health
curl http://localhost:8080/api/applications
```

Create an application:

```bash
curl -X POST http://localhost:8080/api/applications \
  -H "Content-Type: application/json" \
  -d '{"applicantName":"Asha Sharma","product":"Commercial Property","requestedAmount":250000,"status":"Submitted"}'
```

## 7. Run components locally without Kubernetes (optional)

Backend:

```bash
cd backend
dotnet restore
dotnet run
```

Set `ConnectionStrings__Default` to a reachable PostgreSQL connection string first.

Frontend:

```bash
cd frontend
npm install
npm run dev
```

For local Vite development, set `VITE_API_BASE_URL=http://localhost:8080` in `frontend/.env.local`.

## Important learning note

`EnsureCreated()` is used to keep this learning project easy to start. In a production application, use EF Core migrations, managed database credentials, TLS, network policies, resource requests/limits, backups, and a proper secret manager. The demo credentials in `k8s/00-postgres.yaml` are for local practice only.

## Interview explanation (60–90 seconds)

"I built a small underwriting application with a React frontend, ASP.NET Core REST API and PostgreSQL. I containerized the frontend and API separately and deployed them to Minikube. Kubernetes Services provide stable service discovery, Deployments manage the stateless application replicas, and PostgreSQL runs as a StatefulSet with persistent storage. I configured the API using environment variables backed by a Kubernetes Secret, and added health probes so Kubernetes can detect unhealthy containers. I can demonstrate logs, pod replacement, scaling, service connectivity and persistent storage."

## Suggested next increments

1. Add `Party` and `MasterData` endpoints and tables.
2. Add `Notes` and `Review` workflows.
3. Add a separate notification worker using a queue.
4. Add Terraform to provision an Azure Container Apps/AKS-style environment and Azure Database for PostgreSQL.
5. Add CI/CD with build, test, image scan, push and deployment stages.
