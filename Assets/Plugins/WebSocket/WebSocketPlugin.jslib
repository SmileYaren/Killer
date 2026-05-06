mergeInto(LibraryManager.library, {
    // 全局状态
    _websocket_nextId: 1,
    _websocket_sockets: {},

    WebSocketCreate: function(url, onOpen, onError, onMessage, onClose) {
        var socketId = this._websocket_nextId++;
        var ws = new WebSocket(UTF8ToString(url));
        
        ws.binaryType = 'arraybuffer';
        
        ws.onopen = function() {
            if (onOpen) {
                dynCall('vi', onOpen, [socketId]);
            }
        };
        
        ws.onerror = function(event) {
            if (onError) {
                var errorMsg = event.message || 'WebSocket error';
                var errorPtr = allocate(intArrayFromString(errorMsg), 'i8', ALLOC_NORMAL);
                dynCall('vii', onError, [socketId, errorPtr]);
                _free(errorPtr);
            }
        };
        
        ws.onmessage = function(event) {
            if (onMessage) {
                if (event.data instanceof ArrayBuffer) {
                    // 二进制消息
                    var data = new Uint8Array(event.data);
                    var dataPtr = _malloc(data.length);
                    HEAPU8.set(data, dataPtr);
                    dynCall('viii', onMessage, [socketId, dataPtr, data.length]);
                    _free(dataPtr);
                } else {
                    // 文本消息 - 转为 UTF-8 字节
                    var encoder = new TextEncoder();
                    var data = encoder.encode(event.data);
                    var dataPtr = _malloc(data.length);
                    HEAPU8.set(data, dataPtr);
                    dynCall('viii', onMessage, [socketId, dataPtr, data.length]);
                    _free(dataPtr);
                }
            }
        };
        
        ws.onclose = function(event) {
            if (onClose) {
                dynCall('vii', onClose, [socketId, event.code || 1000]);
            }
        };
        
        _websocket_sockets = ws;
        return socketId;
    },

    WebSocketSend: function(socketId, message) {
        var ws = _websocket_sockets;
        if (ws) {
            ws.send(UTF8ToString(message));
        }
    },

    WebSocketSendBinary: function(socketId, data, dataLength) {
        var ws = _websocket_sockets;
        if (ws) {
            var bytes = HEAPU8.slice(data, data + dataLength);
            ws.send(bytes.buffer);
        }
    },

    WebSocketClose: function(socketId) {
        var ws = _websocket_sockets;
        if (ws) {
            ws.close();
            delete _websocket_sockets;
        }
    }
});