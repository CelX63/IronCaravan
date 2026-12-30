using Game.Simulation;
using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class TrainOrderView : MonoBehaviour
    {
        [SerializeField] private WagonRowView[] rows;
        [SerializeField] private TMP_Text total;
        [SerializeField] private TMP_Text noWagons;

        public void Show(ExpeditionTrain train)
        {
            noWagons.enabled = train.WagonCount == 0;
            total.enabled = train.WagonCount > rows.Length;
            total.SetText("{0} WAGONS", train.WagonCount);
            for (int i = 0; i < rows.Length; i++)
            {
                if (i < train.WagonCount)
                    rows[i].Show(train.WagonAt(i));
                else
                    rows[i].Hide();
            }
        }
    }
}
