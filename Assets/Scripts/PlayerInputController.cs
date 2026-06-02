using UnityEngine;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField] private ClimbingController logicController;
    [SerializeField] private Camera mainCamera; // Посилання на головну камеру

    void Update()
    {
        // 1. Використання магнезії на клавішу C
        if (Input.GetKeyDown(KeyCode.C))
        {
            logicController.UseChalk();
        }

        // 2. Ініціація руху до зачепу через лівий клік миші
        if (Input.GetMouseButtonDown(0))
        {
            // Пускаємо промінь з екрана через курсор миші
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                // Перевіряємо, чи об'єкт, по якому клікнули, має компонент зачепа
                HoldComponent hold = hit.collider.GetComponent<HoldComponent>();
                if (hold != null)
                {
                    // Віддаємо команду контролеру почати рух до цієї точки
                    logicController.InitiateMovementToHold(hold);
                }
            }
        }
    }
}