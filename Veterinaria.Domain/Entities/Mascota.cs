using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Veterinaria.Domain.Entities;

public class Mascota
{
  [Key] // Esto define que Id es la clave primaria
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Autogenerado
  public int Id { get; set; }
  public string Nombre { get; set; } = string.Empty;
  public string Raza { get; set; } = string.Empty;
  public string Sexo { get; set; } = string.Empty;
  public int Edad { get; set; }
  public float Peso { get; set; }
  public int ClienteId { get; set; }
  public int EspecieId { get; set; }
  public Cliente? Cliente { get; set; }
  public Especie? Especie { get; set; }
  public ICollection<Consulta>? Consultas { get; set; }
  public ICollection<HistorialMedico>? HistorialesMedicos { get; set; }
}