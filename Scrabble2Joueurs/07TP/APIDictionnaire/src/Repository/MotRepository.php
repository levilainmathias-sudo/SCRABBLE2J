<?php

namespace App\Repository;

use App\Entity\Mot;
use Doctrine\Bundle\DoctrineBundle\Repository\ServiceEntityRepository;
use Doctrine\Persistence\ManagerRegistry;

/**
 * @extends ServiceEntityRepository<Mot>
 */
class MotRepository extends ServiceEntityRepository
{
    public function __construct(ManagerRegistry $registry)
    {
        parent::__construct($registry, Mot::class);
    }

    public function findLesMots(?int $minLettres, ?int $maxLettres)
    {
        // construit un QueryBuilder pour interroger l'entité "Mot"
        $query = $this->createQueryBuilder('m')
        ->select('m.mot');
       
        if ($minLettres !== null) {
            $query->andWhere('m.nombreLettres >= :min')
            ->setParameter('min', $minLettres);
        }

        if ($maxLettres !== null) {
            $query->andWhere('m.nombreLettres <= :max')
            ->setParameter('max', $maxLettres);
        }

        $query->orderBy('m.mot', 'ASC');
        
        return $query->getQuery()->getResult(\Doctrine\ORM\Query::HYDRATE_SCALAR_COLUMN);
    }
}
