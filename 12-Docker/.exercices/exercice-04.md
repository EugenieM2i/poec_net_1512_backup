# Exercice Docker #4 - Création d'une communication entre conteneurs

## Objectifs

Appréhender le fonctionnement de Docker et de ses réseaux

## Sujet

Via l'utilisation de Docker Desktop, de l'image de MySQL disponible sur DockerHub ainsi que des commandes de terminal, réaliser le déploiement d'une base de données conservant ses données ainsi que d'un client MySQL: 

* Rechercher une image de base de données MySQL
* Récupérer l'image sur notre ordinateur
* Lancer un conteneur à partir d'une image de ce SGBD de sorte à ce que l'on puisse persister les données et que l'on puisse communiquer avec par la suite
* Créer un conteneur à partir d'une image style Ubuntu et le brancher au même réseau que le conteneur de base de données
* Y installer le client MySQL
* Interroger le serveur MySQL à partir du client et y créer une table ainsi que des données