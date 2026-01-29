using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExoScaffolding.Models.Profile
{
    public class EditForm
    {
        [ScaffoldColumn(false)]
        public int Id { get; set; }
        [DisplayName("Prénom : ")]
        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(32, MinimumLength =2, ErrorMessage = "Le prénom doit être composé de 2 à 32 caractères")]
        public string FirstName { get; set; }
        [DisplayName("Nom de famille : ")]
        [Required(ErrorMessage = "Le nom de famille est obligatoire")]
        [StringLength(32, MinimumLength =2, ErrorMessage = "Le nom de famille doit être composé de 2 à 32 caractères")]
        public string LastName { get; set; }
        [DisplayName("Ville de résidence : ")]
        [StringLength(32, MinimumLength =2, ErrorMessage = "La ville de résidence doit être composé de 2 à 32 caractères")]
        public string? ResidentialCity { get; set; }
        [DisplayName("Description : ")]
        [StringLength(256, MinimumLength = 24, ErrorMessage = "Votre description doit être composé de 24 à 256 caractères")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }
        [DisplayName("S'inscrire à la newsletter ? ")]
        public bool SubscribedNewsLetter { get; set; }
    }
}
