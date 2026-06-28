using System;
using UnityEngine;

namespace DefaultNamespace
{
	[RequireComponent(typeof(PositionSaver))]
	public class ReplayMover : MonoBehaviour
	{
		private PositionSaver _save;

		private int _index;
		private PositionSaver.Data _prev;
		private float _duration;

		private void Start()
		{
            ////todo comment: зачем нужны эти проверки?
            ////answer comment: Проверяем наличие компонента 'PositionSaver' и чтобы массив из 'Data' (Records) не был пустым
            if (!TryGetComponent(out _save) || _save.Records.Count == 0)
			{
				Debug.LogError("Records incorrect value", this);
                //todo comment: Для чего выключается этот компонент?
                //answer comment: Чтобы не выполнялся 'Update'. В противном случае мы упадем с ошибкой, т.к. попытаем обратиться по индексу
				//к тому чего нет, или к тому что пустое
                enabled = false;
			}
		}

		private void Update()
		{
			var curr = _save.Records[_index];
            //todo comment: Что проверяет это условие (с какой целью)? 
            //answer comment: Мы проверяем, что текущее время больше того, что указано в записи
            if (Time.time > curr.Time)
			{
				_prev = curr;
				_index++;
                //todo comment: Для чего нужна эта проверка?
                //answer comment: По сути дела мы проходимся по всем записям и как только понимаем, что они закончились,
				//сразу выключаем компонент
                if (_index >= _save.Records.Count)
				{
					enabled = false;
					Debug.Log($"<b>{name}</b> finished", this);
				}
			}
            //todo comment: Для чего производятся эти вычисления (как в дальнейшем они применяются)?
            //answer comment: В каком временном промежутке находимся между прошлой записью и текущим временем
            var delta = (Time.time - _prev.Time) / (curr.Time - _prev.Time);
            //todo comment: Зачем нужна эта проверка?
            //answer comment: Если будет деление на ноль, то получим ошибку. Это означает что мы не сдвинулись.
			//поэтому и устанавливаем дельту как 0f
            if (float.IsNaN(delta)) delta = 0f;
			//todo comment: Опишите, что происходит в этой строчке так подробно, насколько это возможно
			//answer comment: Мы берем предыдущую позитицию записи и текущую. На основе дельты определяем положение объекта в данный момент.
			//Отображаем полученные координаты. Тем самым мы достигаем плавного движения, вместо телепортации
			transform.position = Vector3.Lerp(_prev.Position, curr.Position, delta);
		}
	}
}