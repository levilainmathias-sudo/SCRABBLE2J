<?php

namespace App\Controller\API;

use Symfony\Bundle\FrameworkBundle\Controller\AbstractController;
use Symfony\Component\Routing\Attribute\Route;
use Symfony\Component\HttpFoundation\JsonResponse;
use Symfony\Component\HttpFoundation\Request;
use Symfony\Component\HttpFoundation\Response;
use App\Entity\Mot;
use App\Repository\MotRepository;
use Doctrine\ORM\EntityManagerInterface;

class ApiMotController extends AbstractController
{

  #[Route('/api/mots', methods:["GET"])]
  public function getMots(MotRepository $repository, Request $request) : JsonResponse
  {
      // récupération des paramètres optionnels de requête
      $minLettres = $request->query->get('min') !== null ? (int) $request->query->get('min') : null;
      $maxLettres = $request->query->get('max') !== null ? (int) $request->query->get('max') : null;
      
      // récupération des mots
      $mots = $repository->findLesMots($minLettres, $maxLettres);
      
      // renvoi des données en JSON
      return $this->json(
        [ 'total' => count($mots),
          'mots' => $mots
        ],Response::HTTP_OK);
  
  }

  #[Route('/api/mots/{mot}', methods :["GET"])]  //{mot} est un paramètre de route
  public function getMotByLibelle(MotRepository $repository, string $mot) : JsonResponse
  {
      // récupération du mot à partir de son libellé 
      $motEntity = $repository->findOneBy(['mot' => $mot]);

      if (!$motEntity) {
        // renvoi d'une erreur (en JSON)
        return $this->json(['erreur'=> 'Mot non trouvé dans le dictionnaire du Scrabble'], Response::HTTP_NOT_FOUND);
      }
      else {
        // renvoi des données du mot (en JSON)
        return $this->json([
            'mot' => $motEntity->getMot(),
            'definition' => $motEntity->getDefinition(),
            'nombre_lettres' => $motEntity->getNombreLettres()
          ], Response::HTTP_OK);
      }
  }

  #[Route('/api/mots', methods :["POST"])]
  public function createMot(
      Request $request, 
      MotRepository $repository,
      EntityManagerInterface $entityManager
   ) : JsonResponse
  {
    // récupère le contenu JSON de la requête
    $data = json_decode($request->getContent(), true);

    // vérifie que les éléments mot et definition sont fournis
    // si NON, renvoi d'une erreur
    if (!isset($data['mot']) || !isset($data['definition'])) {
      return new JsonResponse(['erreur' => 'Les champs [mot] et [definition] sont requis'], Response::HTTP_BAD_REQUEST);
    }

    // vérifie si le mot existe déjà dans le dictionnaire
    // si OUI, renvoi d'une erreur
    $motEntity = $repository->findOneBy(['mot' => $data['mot']]);
    if($motEntity){
      return new JsonResponse(['erreur' => 'Ce mot existe déjà dans le dictionnaire'], Response::HTTP_CONFLICT);
    }

    // instanciation d'un Mot
    $motCree = new Mot($data['mot'],$data['definition']);
    // enregistre le nouveau Mot dans la base de données
    $entityManager->persist($motCree);
    $entityManager->flush();
    
    // envoi réponse de succès de la création
    return $this->json(['message' => 'Création du mot réussie'], Response::HTTP_CREATED);
  }

  #[Route('/api/mots/{mot}', methods :["PUT"])]
  public function updateDefinitionMot(
      string $mot,
      Request $request, 
      EntityManagerInterface $entityManager,
   ) : JsonResponse
  {
      // recherche le mot dans la base de données
      $motEntity = $entityManager->getRepository(Mot::class)->findOneBy(['mot' => $mot]);
      if (!$motEntity) {
          // renvoi d'un message d'information (en JSON)
          return $this->json(['message'=> 'Mot non trouvé dans le dictionnaire du Scrabble'], Response::HTTP_NOT_FOUND);
      }

      // récupère le contenu JSON de la requête
      $data = json_decode($request->getContent(), true);
      // vérifie que la définition du mot est fournie
      if (!isset($data['definition'])) {
        return new JsonResponse(['erreur' => 'Le champs [definition] est requis'], Response::HTTP_BAD_REQUEST);
      }
      // modifie la définition du Mot
      $motEntity->setDefinition($data['definition']);
      // enregistre le mot modifié dans la base de données
      $entityManager->flush();

      // envoi réponse de succès de la mise à jour
      return $this->json(['message' => 'Mise à jour mot réussie'], Response::HTTP_OK);
   }
      
   #[Route('/api/mots/{mot}', methods :["DELETE"])]
   public function deleteMot(
       string $mot,
       EntityManagerInterface $entityManager
   ) : JsonResponse
   {
       // récupère l'entité à supprimer
       $motEntity = $entityManager->getRepository(Mot::class)->findOneBy(['mot' => $mot]);
       
       // vérifie si l'entité existe
       if (!$motEntity) {
        return new JsonResponse(['erreur' => 'Le mot n\'existe pas dans le dictionnaire'], Response::HTTP_NOT_FOUND);
       }

       // supprime l'entité de la base de données
       $entityManager->remove($motEntity);
       $entityManager->flush();

       // envoi réponse vide
       return new JsonResponse(null, Response::HTTP_NO_CONTENT);
   }
}
