<?php

namespace App\Entity;

use App\Repository\MotRepository;
use Doctrine\DBAL\Types\Types;
use Doctrine\ORM\Mapping as ORM;

#[ORM\Entity(repositoryClass: MotRepository::class)]
class Mot
{
    #[ORM\Id]
    #[ORM\GeneratedValue]
    #[ORM\Column]
    private ?int $id = null;

    #[ORM\Column(length: 255)]
    private ?string $mot = null;

    #[ORM\Column(type: Types::TEXT, nullable: true)]
    private ?string $definition = null;

    #[ORM\Column]
    private ?int $nombreLettres = null;


    public function __construct(string $mot, ?string $definition)
    {
        $this->mot = $mot;
        $this->definition = $definition;
        $this->nombreLettres = mb_strlen($mot);
    }

    public function getId(): ?int
    {
        return $this->id;
    }

    public function getMot(): ?string
    {
        return $this->mot;
    }

    public function getDefinition(): ?string
    {
        return $this->definition;
    }

    public function getNombreLettres(): ?int
    {
        return $this->nombreLettres;
    }

    public function setDefinition($uneDefinition) :void
    {
        $this->definition = $uneDefinition;
    }

    public function setNombreLettres() :void
    {
        $this->nombreLettres = mb_strlen($this->mot);
    }
}
