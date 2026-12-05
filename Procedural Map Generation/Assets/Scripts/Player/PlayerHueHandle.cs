using UnityEngine;

public class PlayerHueHandle : MonoBehaviour
{
    [SerializeField]
    HueVariables hueVariables;
    [SerializeField]
    Renderer upPiece, bowPiece, skirt, legs, head;
    [SerializeField]
    Animator animator;
    [SerializeField]
    RuntimeAnimatorController defaultController;
    [SerializeField]
    GameObject[] scissors, bowNeedle, wheel;

    void Awake()
    {
        hueVariables.SetHue += SetHue;
        SetHue();
    }

    private void OnDestroy()
    {
        hueVariables.SetHue -= SetHue;
    }

    public void SetHue()
    {
        var self = hueVariables.TaylaElements;
        var headMaterials = head.materials;
        var legsMaterials = legs.materials;

        foreach (GameObject piece in scissors) piece.SetActive(false);
        foreach (GameObject piece in bowNeedle) piece.SetActive(false);
        foreach (GameObject piece in wheel) piece.SetActive(false);

        switch (hueVariables.hue)
        {
            case HueVariables.HueStyle.MAGENTA:
                upPiece.material = self.magenta.materials.upPiece;
                bowPiece.material = self.magenta.materials.upPiece;
                skirt.material = self.magenta.materials.skirt;
                legsMaterials[0] = self.magenta.materials.legs;
                legsMaterials[1] = self.magenta.materials.skirt;
                legs.materials = legsMaterials;
                headMaterials[3] = self.magenta.materials.eyes;
                head.materials = headMaterials;
                animator.runtimeAnimatorController = self.magenta.animatorController;
                foreach (GameObject piece in scissors) piece.SetActive(true);

                break;

            case HueVariables.HueStyle.CYAN:
                upPiece.material = self.cyan.materials.upPiece;
                bowPiece.material = self.cyan.materials.upPiece;
                skirt.material = self.cyan.materials.skirt;
                legsMaterials[0] = self.cyan.materials.legs;
                legsMaterials[1] = self.cyan.materials.skirt;
                legs.materials = legsMaterials;
                headMaterials[3] = self.cyan.materials.eyes;
                head.materials = headMaterials;
                animator.runtimeAnimatorController = self.cyan.animatorController;
                foreach (GameObject piece in bowNeedle) piece.SetActive(true);

                break;

            case HueVariables.HueStyle.YELLOW:
                upPiece.material = self.yellow.materials.upPiece;
                bowPiece.material = self.yellow.materials.upPiece;
                skirt.material = self.yellow.materials.skirt;
                legsMaterials[0] = self.yellow.materials.legs;
                legsMaterials[1] = self.yellow.materials.skirt;
                legs.materials = legsMaterials;
                headMaterials[3] = self.yellow.materials.eyes;
                head.materials = headMaterials;
                animator.runtimeAnimatorController = self.yellow.animatorController;
                foreach (GameObject piece in wheel) piece.SetActive(true);

                break;

            case HueVariables.HueStyle.COLORLESS:
                animator.runtimeAnimatorController = defaultController;
                break;
        }
    }
}
