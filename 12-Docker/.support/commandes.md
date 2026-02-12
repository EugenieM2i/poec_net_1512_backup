# Récap des commandes Docker

* Vérifier la version du client ainsi que du serveur docker: 

```bash
docker version
```

* Rechercher une image dans DockerHub: 

```bash
docker search <terme de recherche>
```

* Récupérer une image depuis un registre d'images de conteneur: 

```bash
docker pull <nom de l'image>
```

## Lancement d'un conteneur 

* Lancement d'un conteneur d'image classique: 

```bash
docker run <nom image>
```

* Lancement d'un conteneur d'image avec entrée standard et profil TTY: 

```bash
docker run -i -t <nom image>

# ou

docker run -it <nom image>
```

* Voir les conteneurs en cours d'exécution:

```bash
docker ps

# ou 

docker container ls
```

* Voir tous les conteneurs:

```bash
docker ps -a

# ou 

docker container ls -a
```

* Stopper un conteneur: 

```bash
docker stop <ID | Nom du conteneur>
```

* Supprimer un conteneur: 

```bash
docker rm <ID | Nom du conteneur>
```

* Supprimer les conteneurs à l'arret: 

```bash
docker container prune
```