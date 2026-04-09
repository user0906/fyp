using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoteTailScript : MonoBehaviour
{

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void setLength(float tailLength)
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            Sprite originalSprite = spriteRenderer.sprite;
            float pixelsPerUnit = originalSprite.pixelsPerUnit;
            float cropHeight = tailLength * pixelsPerUnit;
            
            Rect newRect = new Rect(0, originalSprite.rect.height - cropHeight, originalSprite.rect.width, cropHeight);
            Sprite croppedSprite = Sprite.Create(originalSprite.texture, newRect, new Vector2(0.5f, 1f), pixelsPerUnit);
            
            spriteRenderer.sprite = croppedSprite;
        }
    }
}
