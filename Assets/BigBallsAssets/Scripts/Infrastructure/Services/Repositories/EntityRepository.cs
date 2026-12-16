using System.Collections.Generic;
using BigBalls.GameplayObjects;

public class EntityRepository : IEntityRepository
{
    private Dictionary<IEntity, (StatHolder StatHolder, ComponentContainer Container)> _entities = new();

    public void Add (IEntity entity, StatHolder statHolder, ComponentContainer componentContainer)
    {
        if (_entities.ContainsKey(entity))
            return;

        _entities.Add(entity, (statHolder, componentContainer));
    }

    public void Remove (IEntity entity)
    {
        if (_entities.ContainsKey(entity))
            _entities.Remove(entity);
    }

    public StatHolder GetStatHolder (IEntity entity)
    {
        _entities.TryGetValue(entity, out (StatHolder StatHolder, ComponentContainer Container) statHolder);
        return statHolder.StatHolder;
    }

    public ComponentContainer GetContainer (IEntity entity)
    {
        _entities.TryGetValue(entity, out (StatHolder StatHolder, ComponentContainer Container) statHolder);
        return statHolder.Container;
    }


    public List<Ball> GetAllBalls ()
    {
        List<Ball> balls = new List<Ball>();

        foreach (var entity in _entities.Keys)
            if (entity is Ball ball)
                balls.Add(ball);

        return balls;
    }

    public List<Ball> GetPlayerBalls ()
    {
        List<Ball> balls = new List<Ball>();

        foreach (var entity in _entities.Keys)
            if (entity is Ball ball && ball.Config.IsPlayerBall)
                balls.Add(ball);

        return balls;
    }

    public List<Ball> GetEnemyBalls ()
    {
        List<Ball> balls = new List<Ball>();

        foreach (var entity in _entities.Keys)
            if (entity is Ball ball && ball.Config.IsPlayerBall == false)
                balls.Add(ball);

        return balls;
    }


    public List<Enemy> GetAllEnemies ()
    {
        List<Enemy> enemies = new List<Enemy>();

        foreach (var entity in _entities.Keys)
            if (entity is Enemy enemy)
                enemies.Add(enemy);

        return enemies;
    }
}