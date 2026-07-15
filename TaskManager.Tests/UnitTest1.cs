using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TAskManager;

namespace TaskManager.Tests
{

    // AAA (Arrange, Act, Assert) или Подготовка, Действие, Проверка.
    [TestClass]
    public class UnitTest1
    {
        // проверка пустого значения 
        [TestMethod]
        public void ValidateTitle()
        {
            // Arrange
            string emptyTitle = " ";

            // Act
            bool result = AddTask.ValidateTitle(emptyTitle);

            // Assert
            Assert.IsFalse(result, "пустое название");
            // Assert.IsFalse - переданное значение равно false. иначе - вывыд сообщения

        }

        // статус по умолчанию 
        [TestMethod]
        public void DefaultStatus()
        {
            var task = new TaskItem
            {
                Title = "Test"
            };

            // Act & Assert - действие тривиальное (просто прочитать значение)
            Assert.IsFalse(task.IsCompleted, "новая задача должна быть создана со статусом 'Не выполнено'.");
            // обращаемся к свойству задачи и проверяем его
        }

        // создание задачи
        [TestMethod]
        public void TaskItemCreat()
        {
            var task = new TaskItem
            {
                Title = "моя задача",
                Description = "описание",
            };

            // простое чтение свойств. мы проверяем, что объект "помнит" то, что мы в него положили.
            string savedTitle = task.Title;
            string savedDesc = task.Description;

            Assert.AreEqual("моя задача", savedTitle, "название не совпадает с заданным");
            Assert.AreEqual("описание", savedDesc, "описание не совпадает с заданным.");
        }

    }
}
