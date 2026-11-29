namespace Storky.Player
{
    /// <summary>
    /// Leyleğin yerdeyken etkileşime girebildiği nesneler (docs/TEKNIK_TASARIM.md bölüm 5).
    /// StorkController, interactRange içindeki en yakın uygulayıcıyı çağırır.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>Etkileşim tuşuna basıldığında çağrılır.</summary>
        void Interact(StorkController interactor);
    }
}
