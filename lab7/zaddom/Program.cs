namespace zaddom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TripScheduler tripSchedule = new TripScheduler();
            VisitMuseumCommand visitMuseum = new VisitMuseumCommand(new Museum(), "Sztuka Nowoczesnej Sztuki Opierdzielania Się");
            VisitRestaurantCommand visitRestaurant = new VisitRestaurantCommand(new Restaurant(), "Pierogi", 16);
            VisitBoatCruiseCommand visitBoatCruise = new VisitBoatCruiseCommand(new BoatCruise(), 120);
            VisitStadiumTourCommand visitStadiumTour = new VisitStadiumTourCommand(new StadiumTour(), "WISŁA KRAKÓW!!!");

            tripSchedule.Plan.Add(visitMuseum);
            tripSchedule.Plan.Add(visitRestaurant);
            tripSchedule.Plan.Add(visitBoatCruise);
            tripSchedule.Plan.Add(visitStadiumTour);

            tripSchedule.Trip();
        }
    }
}
