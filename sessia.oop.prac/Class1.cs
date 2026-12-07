using System;
using System.Collections.Generic;
using System.Text;

namespace sessia.oop.prac {
    public interface payAble {
        double GetTrafficCost();
        double GetTotalCost();
    }

    public class Tariff {
        public string Name { get; set; } = "";
        public double MonthPay { get; set; }
        public double PriceForGb { get; set; }

        public Tariff() { }
        public Tariff(string name, double monthlyPay, double priceForGb) {
            Name = name;
            MonthPay = monthlyPay;
            PriceForGb = priceForGb;
        }
        public double CalcTraffic(double gb) => gb * PriceForGb;
        public override string ToString() => $"{Name} (Абонплата: {MonthPay} грн, 1 ГБ: {PriceForGb} грн)";
    }
    public class Client : payAble, IComparable<Client> {
        public string FullName { get; set; } = "";
        public Tariff Tariff { get; set; } = new Tariff();
        public double UsedGb { get; set; }

        public Client() { }
        public Client(string fullName, Tariff tariff) {
            FullName = fullName;
            Tariff = tariff;
        }
        public void AddTraffic(double gb) => UsedGb += gb;
        public double GetTrafficCost() => Tariff.CalcTraffic(UsedGb);
        public double GetTotalCost() => Tariff.MonthPay + GetTrafficCost();
        public int CompareTo(Client? other) {
            if (other == null) return 1;
            return GetTotalCost().CompareTo(other.GetTotalCost());
        }
        public override string ToString() => $"{FullName} | Тариф: {Tariff.Name} | Трафік: {UsedGb} ГБ | Всього: {GetTotalCost()} грн";
    }

    public class Provider {
        public List<Tariff> Tariffs { get; set; } = new List<Tariff>();
        public List<Client> Clients { get; set; } = new List<Client>();
        public Provider() { }

        public Provider(List<Tariff> tariffs, List<Client> clients) {
            Tariffs = tariffs;
            Clients = clients;
        }

        public double GetTotalTrafficRevenue() {
            double sum = 0;
            foreach (var c in Clients)
                sum += c.GetTrafficCost();
            return sum;
        }

        public Client? GetBestClient() {
            if (Clients.Count == 0) return null;
            Client best = Clients[0];
            foreach (var c in Clients) {
                if (c.CompareTo(best) > 0)
                    best = c;
            }
            return best;
        }
    }
}
