using UnityEngine;

public class LockerPart : Interactable
{
    public LockerPuzzle lockerPuzzle;
    public LockerPuzzle.LockerPart lockerPart;

    protected override void OnMouseDown() {
        if (OpeningScene.isPlaying) {
            return;
        }
        lockerPuzzle.TryUseItem(lockerPart);
    }

}
