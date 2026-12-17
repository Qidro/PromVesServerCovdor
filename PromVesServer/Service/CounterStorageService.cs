using PromVesServer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PromVesServer.Service
{
    public class CounterStorageService
    {
        private readonly object _lock = new();
        //в колекции будут храниться значения c COM портов
        private readonly Dictionary<int, ScaleState> _values = new();
        //перменные суммы веса 1 весов для табла
        private int sumWeightBoardOne; //в кг.
        private decimal sumWeightBoardOneDecimal; //в т.
        //перменные суммы веса 2 весов для табла
        private int sumWeightBoardTwo; //в кг.
        private decimal sumWeightBoardTwoDecimal; //в т.
        //обновление значения по Id
        public void UpdateValue(int portId, int value)
        {
            //добовляем новое ключ значение, если его не было, или обновляем его значения
            lock (_lock)
            {
                if (!_values.ContainsKey(portId))
                {
                    _values[portId] = new ScaleState();
                }

                _values[portId].Weight = value;
                _values[portId].LastUpdate = DateTime.UtcNow;
                //_values[portId].Online = true;
            }
        }
        //получение значение со всех COM портов (для будущей отправки клиенту)
        public string GetMessage(int scaleNumber)
        {
            lock (_lock)
            {
                //foreach (var state in _values.Values)
                //{
                //    if (DateTime.UtcNow - state.LastUpdate > TimeSpan.FromSeconds(5))
                //    {
                //        state.Online = false;
                //    }
                //}

                //сортировка по ключам и слияния их в стандарт (пример: 123;132;321;312)
                //если с весами с одного com порта нет соединения, то строка будет такая: 123;132;321;OFFLINE
                switch (scaleNumber)
                {
                    case 1:
                    {
                        return string.Join(";", _values
                        .OrderBy(x => x.Key)
                        .Take(2)
                        .Select(x => x.Value.Online
                            ? x.Value.Weight.ToString()
                            : "OFFLINE"));
                    }
                    case 2:
                    {
                         return string.Join(";", _values
                        .OrderBy(x => x.Key)
                        .TakeLast(2)
                        .Select(x => x.Value.Online
                            ? x.Value.Weight.ToString()
                            : "OFFLINE"));
                    }
                    default:
                    {
                            return string.Join(";", _values
                            .OrderBy(x => x.Key)
                            .Select(x => x.Value.Online
                                ? x.Value.Weight.ToString()
                                : "OFFLINE"));
                    }
                }
                //return "";
                //return string.Join(";", _values
                //.OrderBy(x => x.Key)
                //.Select(x => x.Value.Online
                //    ? x.Value.Weight.ToString()
                //    : "OFFLINE"));
            }
        }
        public string GetMessage()
        {
            lock (_lock)
            {
                //foreach (var state in _values.Values)
                //{
                //    if (DateTime.UtcNow - state.LastUpdate > TimeSpan.FromSeconds(5))
                //    {
                //        state.Online = false;
                //    }
                //}

                //сортировка по ключам и слияния их в стандарт (пример: 123;132;321;312)
                //если с весами с одного com порта нет соединения, то строка будет такая: 123;132;321;OFFLINE
                return string.Join(";", _values
                .OrderBy(x => x.Key)
                .Select(x => x.Value.Online
                    ? x.Value.Weight.ToString()
                    : "OFFLINE"));
            }
        }
        public string GetWeight(int numberScale)
        {
            lock (_lock)
            {
                //foreach (var state in _values.Values)
                //{
                //    if (DateTime.UtcNow - state.LastUpdate > TimeSpan.FromSeconds(5))
                //    {
                //        state.Online = false;
                //    }
                //}

                //сортировка по ключам и слияния их в стандарт (пример: 123;132;321;312)
                //если с весами с одного com порта нет соединения, то строка будет такая: 123;132;321;OFFLINE
                switch (numberScale)
                {
                    case 1:
                        {
                            //if (_values.TryGetValue(1, out var value1) &&
                            //    _values.TryGetValue(2, out var value2))
                            //{
                                return string.Join(";", _values
                                .OrderBy(x => x.Key)
                                .Take(2)
                                .Select(x => x.Value.Online
                                    ? x.Value.Weight.ToString()
                                    : "OFFLINE"));
                                //var firstTwo = _values
                                //.OrderBy(x => x.Key)
                                //.Take(2)
                                //.Select(x => x.Value.Online
                                //? x.Value.Weight.ToString()
                                //: "OFFLINE"));
                                //.ToList();
                                //sumWeightBoardOne = firstTwo[0].Weight + firstTwo[1].Weight;

                                //sumWeightBoardOneDecimal =
                                //    Math.Round(
                                //        (decimal)sumWeightBoardOne / 1000m,
                                //        2);

                                //return sumWeightBoardOneDecimal;
                            //}

                            //return "0";
                        }
                    //break;
                    case 2:
                        {
                            return string.Join(";", _values
                                .OrderBy(x => x.Key)
                                .TakeLast(2)
                                .Select(x => x.Value.Online
                                    ? x.Value.Weight.ToString()
                                    : "OFFLINE"));

                            //if (_values.TryGetValue(3, out var value1) &&
                            //    _values.TryGetValue(4, out var value2))
                            //{
                            //    var lastTwo = _values
                            //    .OrderBy(x => x.Key)
                            //    .TakeLast(2)
                            //    .Select(x => x.Value)
                            //    .ToList();
                            //    sumWeightBoardTwo = lastTwo[0].Weight + lastTwo[1].Weight;

                            //    sumWeightBoardTwoDecimal =
                            //        Math.Round(
                            //            (decimal)sumWeightBoardTwo / 1000m,
                            //            2);

                            //    return sumWeightBoardTwoDecimal;
                            //}

                            //return 0m;
                        }

                        //break;
                }
                return "0";
                //int sumWeight = _values[1].Weight + _values[2].Weight;

                //return 0;

            }
        }
    }
}
