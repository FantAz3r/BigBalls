using System.Collections.Generic;
using BigBalls.GameplayObjects;

public interface IEntityRepository
{
    void Remove(IEntity entity);
    StatHolder GetStatHolder(IEntity entity);
    ComponentContainer GetContainer(IEntity entity);
    void Add(IEntity entity, StatHolder statHolder, ComponentContainer componentContainer);
    List<Ball> GetPlayerBalls ();
    List<Ball> GetEnemyBalls ();
    List<Ball> GetAllBalls ();
    List<Enemy> GetAllEnemies ();
}