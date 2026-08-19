#include "splashkit.h"
using std::to_string;
struct user_data
{
    string name;
    double rate;
    double initial_amount;
};
user_data read_user_data()
{
    user_data n; 
    write("Enter account name: ");
    n.name = read_line();
    write("Enter interest percent (+/-): ");
    n.rate = stoi(read_line());
    write("Enter initial amount: ");
    n.initial_amount = stod(read_line());
    if(n.initial_amount<0)
{
    write_line("Not valid");
    n.initial_amount = stoi(read_line());
}
    return n;
}

void print_account(const user_data &u)
{
    write_line("Account: " + u.name);
    write_line("Rate: " + to_string(u.rate) + "%");
    write_line("Balance: " + to_string(u.initial_amount));
}


void actions()
{
    write_line("1: Print account details");
    write_line("2: Deposit");
    write_line("3: Withdraw");
    write_line("4: Add Interest");
    write_line("5: Quit");
}

void deposit(user_data &u)
{
    double amount;
    write("Amount deposited: ");
    amount = (stod(read_line()));

    while(amount < 0)
    {
        write_line("Please enter a value larger than or equal to 0");
        write("Amount deposited: ");
        amount =  (stod(read_line()));

    }

    u.initial_amount = u.initial_amount + amount;
    write_line("Balance: " + to_string(u.initial_amount));
}

void withdraw(user_data &u)
{
    double amount;
    write("Amount withdrawn: ");
    amount = (stod(read_line()));

    while(amount < 0)
    {
        write_line("Please enter a value larger than or equal to 0");
        write("Amount withdrawn: ");
        amount = (stod(read_line()));
    }

    u.initial_amount -= amount;
    write_line("Balance: " + to_string(u.initial_amount));
}

void add_interest(user_data &u)
{
    int days;
    write("Interest for how many days: ");
    days = (stod(read_line()));

    double daily_rate_percent = u.rate / 365.0; // percent per day
    double interest = u.initial_amount * (daily_rate_percent / 100.0) * days;

    write_line("Rate is " + to_string(u.rate) + "% PA = " + to_string(daily_rate_percent) + "%");
    write_line("Interest = " + to_string(interest));

    u.initial_amount += interest;
    write_line("Balance = " + to_string(u.initial_amount));
}




int main()
{
    user_data u = read_user_data();

    int option = 0;

    while(option != 5)
    {
        actions();

        write("Option: ");
        option = stoi(read_line());

        if(option == 1)
        {
            print_account(u);
        }
        else if(option == 2)
        {
            deposit(u); 
        }
        else if(option == 3)
        {
            withdraw(u);
        }
        else if(option == 4)
        {
            add_interest(u);
        }
        
    }

    return 0;
}
