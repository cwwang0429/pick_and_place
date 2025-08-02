clear server;
clear time;
clear acc_x;
clear acc_y;
clear acc_z;

server = tcpserver("127.0.0.1", 4000);
server.ConnectionChangedFcn = @requestDataCommand;
configureCallback(server, "byte", 12, @readArduinoData);

% while true
%     % 這裡可以加入一些額外的程式碼，或者留空
%     % 暫停一段時間，以避免 CPU 過度佔用
%     pause(1);
% end

function requestDataCommand(src,~)
    if src.Connected
        % Display the server object to see that Arduino client has connected to it.
        disp("The Connected and ClientAddress properties of the tcpserver object show that the Arduino is connected.")
        disp(src)
        
        % Request the Arduino to send data.
        %disp("Send the command: 1")
        %write(src,1,"uint8");
    end
end

function readArduinoData(src,~)
    % 這裡假設從 Arduino 發送的數據是連續的三個 float，並且它們按照順序發送
    % 一個 float 是 4 個字節，因此 BytesAvailableFcnCount/4 就是期望接收的 float 數量
    data = read(src, 12, "uint8");
        
    % 將字節數據轉換為三個連續的 float

    f1 = double(typecast(uint8(data(1:4)), 'single'));
    f2 = double(typecast(uint8(data(5:8)), 'single'));
    f3 = double(typecast(uint8(data(9:12)), 'single'));

    % 在原始圖表中持續畫新的數據
    plotFloats(f1, f2, f3);
end

% 繪製曲線的函式
function plotFloats(f1, f2, f3)
    persistent t;
    persistent t_start;
    persistent f1_line;
    persistent f2_line;
    persistent f3_line;
    persistent acc_x;
    persistent acc_y;
    persistent acc_z;
    
    if isempty(t)
        t = 0;
        t_start = 0;
        tic;

        % f1_line = plot(t, f1, 'r-');
        % hold on;
        % f2_line = plot(t, f2, 'g-');
        % f3_line = plot(t, f3, 'b-');
        % hold off;
        % 
        % xlabel('Time');
        % ylabel('Value');
        % legend('f1', 'f2', 'f3');
        % title('Received Float Values');
        
        figure;
        acc_x = [f1];
        f1_line = plot(t, f1, 'r-');
        xlabel('Time');
        %ylabel('Value');
        ylabel('x-axis velocity');
        %title('x m/s^2');
        title('V(x-axis) ');
        legend('f1');
        
        figure;
        acc_y = [f2];
        f2_line = plot(t, f2, 'g-');
        xlabel('Time');
        %ylabel('Value');
        ylabel('y-axis velocity');
        %title('y m/s^2');
        title('V(y-axis) ');
        legend('f2');
        
        figure;
        acc_z = [f3];
        f3_line = plot(t, f3, 'b-');
        xlabel('Time');
        %ylabel('Value');
        ylabel('z-axis velocity');
        %title('z m/s^2');
        title('V(z-axis) ');
        legend('f3');

    else
        t_now = toc;
        t_elapsed = (t_now - t_start);
        if(t_elapsed < 0) 
            t = [];
            return;
        end
        t_start = t_now;
        t = [t, t(end)+t_elapsed];  % 添加新的時間點
        
        acc_x = [acc_x, f1];
        acc_y = [acc_y, f2];
        acc_z = [acc_z, f3];

        % 更新曲線的數據
        set(f1_line, 'XData', t, 'YData', acc_x);
        set(f2_line, 'XData', t, 'YData', acc_y);
        set(f3_line, 'XData', t, 'YData', acc_z);

        % 將時間和值存入 Workspace
        assignin('base', 'time1', t);
        assignin('base', 'acc_x', acc_x);
        assignin('base', 'acc_y', acc_y);
        assignin('base', 'acc_z', acc_z);
    end
end

