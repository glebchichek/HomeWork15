#include <iostream>
using namespace std;

union Number {
    int intNumber;
    char charNumber[9]; 
};

struct Car {
    char color[15];
    char model[20];
    bool isWord;
    Number number;
};

void get_info(Car& car) {
    cout << "Enter color of the car: ";
    cin.ignore();
    cin.getline(car.color, 15);
    cout << "Enter model of the car: ";
    cin.getline(car.model, 20);
    cout << "Enter type of car number (0-number, 1-word): ";
    cin >> car.isWord;
    if (car.isWord) {
        cout << "Enter char number (up to 8 symbols): ";
        cin.ignore();
        cin.getline(car.number.charNumber, 9);
    }
    else {
        cout << "Enter int number (5 numbers): ";
        cin >> car.number.intNumber;

    }
}

void printCar( Car& car) {
    cout << "Color: " << car.color << endl;
    cout << "Model: " << car.model << endl;
    cout << "Number: ";
    if (car.isWord)
        cout << car.number.charNumber;
    else
        cout << car.number.intNumber;
    cout << endl;
}

void printAllCars(Car* arr, int size) {
    cout << "All cars information: \n";
    for (int i = 0; i < size; i++)
    {
        printCar(arr[i]);
        cout << endl;
    }
}

void carEdit(Car& car) {
    cout << "Edited car: \n";
    get_info(car);
}

void searchByNumber(Car* arr, int size) {
    int type;
    int intNum = 0;
    char charNum[9]{};
    cout << "Enter type of number (1-int, 2-char): ";
    cin >> type;
    if (type == 1) {
        cout << "Enter int number: ";
        cin >> intNum;
    }
    else if (type == 2) {
        cout << "Enter char number: ";
        cin.ignore();
        cin.getline(charNum, 9);
    }
    else {
        cout << "Wrong type!" << endl;
        return;
    }

    bool found = false;
    for (size_t i = 0; i < size; i++)
    {
        if ((type == 1 && !arr[i].isWord && arr[i].number.intNumber == intNum) ||
            (type == 2 && arr[i].isWord && strcmp(arr[i].number.charNumber, charNum) == 0))
        {
            cout << "Here is car with this number: \n";
            printCar(arr[i]);
            cout << endl;
            found = true;
        }
      
    }
    if (!found) {
        cout << "There is no cars with this number!";
    }
}

int main() {
    const int size = 3;
    Car cars[size];
    
    for (size_t i = 0; i < size; i++)
    {
        get_info(cars[i]);
        cout << endl;
    }

    int choice;
    cout << "Enter your choice (1-print all cars, 2-search by number): ";
    cin >> choice;

    switch (choice) {
    case 1:
        printAllCars(cars, size);
        break;

    case 2:
        if (cars) {
            searchByNumber(cars, size);
        }
        break;
    default:
        cout << "Invalid choice";
    }
}

