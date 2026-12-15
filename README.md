# Partie 0 : changement du code en anglais dans la partie Characteristics.



# Partie 1 : Partie 1 — Compléter le repository générique.



ajout de la méthode : List<E>

&#x20;  public virtual List<E> GetAll() 

&#x20;   {

&#x20;       using var context = new RpgDbContext();

&#x20;       return context.Set<E>().ToList();

&#x20;   }



de la méthode E? 



&#x20;       public virtual E? GetById(int id)

&#x20;       {

&#x20;           using var context = new RpgDbContext();

&#x20;           return context.Set<E>().Find(id);

&#x20;       }



GetAll() renvoie toutes les lignes de la table associée à l'entité sous forme de List<E>.

GetById(int id) renvoie l'entité dont la clé primaire correspond à id, ou null si elle n'existe pas.



# Partie 2 : Création du fichier JobEntity et des modifications qui suivent : 



Le fichier JobEntity.cs définit l'entité JobEntity qui représente un métier et son repository JobRepository sur le modèle de CharacterEntity.



JobRepository hérite de DbRepository<JobEntity> et redéfinit OnModelCreating pour configurer le mapping SQL :



Name est obligatoire et limité à 30 caractères (IsRequired, HasMaxLength(30)). Équivalent en annotations : \[Required] et \[MaxLength(30)].

Name est unique : deux métiers ne peuvent pas porter le même nom (HasIndex(...).IsUnique()). 



Enfin JobRepository est enregistré dans RpgDbContext.OnModelCreating à côté de CharacterRepository pour que sa configuration soit prise en compte par Entity Framework.



# Partie 3 : L’entité RaceEntity : des modificateurs de caractéristiques 



Characteristic ne fixe plus de valeur par défaut : le constructeur sans paramètre et les = 10 ont été retirés, donc new Characteristic() donne 0 partout. Cela convient à un modificateur neutre, comme ceux d'une race.



La méthode de fabrique Characteristic.All(value) donne la même valeur aux six caractéristiques. CharacterEntity initialise désormais Caracteristics avec Characteristic.All(10). L'expression with permet de modifier quelques valeurs seulement, par exemple Characteristic.All(10) with { Strength = 14 }.



Deux constantes, ModifierMin = -5 et ModifierMax = 5, définissent les bornes d'un modificateur. La méthode statique HasModifierRange<E> pose une contrainte CHECK par colonne de caractéristique (Carac\_Strength, etc.), ce qui fait garantir la règle par la base de données. Elle n'est pas appelée dans CharacterRepository, car les valeurs propres d'un personnage ne sont pas des modificateurs.



