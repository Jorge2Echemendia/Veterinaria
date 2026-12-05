namespace Veterinaria.Client.Components;

/// <summary>
/// Marca una página que exige sesión. A diferencia de [Authorize], no se convierte
/// en metadato de endpoint en el servidor: la comprobación la hace el router del
/// cliente con el estado de autenticación basado en el JWT de localStorage.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class RequiresLoginAttribute : Attribute
{
}
