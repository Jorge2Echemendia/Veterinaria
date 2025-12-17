using System;
using System.Collections.Generic;

namespace Veterinaria.Domain.Entities;

public class Mascota
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Especie { get; set; }
    public string Raza { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public float Peso { get; set; }
  //  public int ClienteId { get; set; }
  //  public Cliente Cliente { get; set; }
  //  public ICollection<Consulta>Consultas{ get; set; }
}